using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Catalog.Api.Caching;

// L1 = локальна пам'ять процесу; L2 = Redis.
// У разі недоступності Redis метод продовжує роботу через L1/БД.
public sealed class CatalogCache(
    IMemoryCache memory,
    IDistributedCache distributed,
    ILogger<CatalogCache> logger)
{
    private static readonly TimeSpan L1Sliding = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan L1Absolute = TimeSpan.FromHours(1);
    private static readonly TimeSpan L2Ttl = TimeSpan.FromMinutes(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct)
    {
        if (memory.TryGetValue(key, out T? l1) && l1 is not null)
        {
            logger.LogInformation("Cache hit {CacheKey} {CacheLevel}", key, "L1");
            return l1;
        }

        logger.LogInformation("Cache miss {CacheKey} {CacheLevel}", key, "L1");
        try
        {
            var json = await distributed.GetStringAsync(key, ct);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var l2 = JsonSerializer.Deserialize<T>(json, JsonOptions);
                if (l2 is not null)
                {
                    logger.LogInformation("Cache hit {CacheKey} {CacheLevel}", key, "L2");
                    PutL1(key, l2);
                    return l2;
                }
            }
            logger.LogInformation("Cache miss {CacheKey} {CacheLevel}", key, "L2");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis unavailable for {CacheKey}; caller should load database", key);
        }

        return default;
    }

    public async Task SetAsync<T>(string key, T value, CancellationToken ct)
    {
        PutL1(key, value);
        try
        {
            await distributed.SetStringAsync(key, JsonSerializer.Serialize(value, JsonOptions),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = L2Ttl }, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not write Redis key {CacheKey}; L1 remains populated", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct)
    {
        memory.Remove(key);
        try { await distributed.RemoveAsync(key, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not invalidate Redis key {CacheKey}", key);
        }
    }

    private void PutL1<T>(string key, T value) =>
        memory.Set(key, value, new MemoryCacheEntryOptions
        {
            Size = 1,
            SlidingExpiration = L1Sliding,
            AbsoluteExpirationRelativeToNow = L1Absolute
        });
}
