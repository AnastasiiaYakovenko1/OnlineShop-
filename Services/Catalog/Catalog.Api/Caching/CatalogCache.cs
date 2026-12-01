using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Platform.ServiceDefaults;

namespace Catalog.Api.Caching;

public sealed class CatalogCache(
    IMemoryCache memory,
    IDistributedCache distributed,
    ILogger<CatalogCache> logger)
{
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan L2Ttl = TimeSpan.FromMinutes(30);
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct)
    {
        if (memory.TryGetValue(key, out T? cached) && cached is not null)
        {
            CacheMetrics.Hit("L1", "catalog");
            logger.LogInformation("Cache hit L1: {CacheKey}", key);
            return cached;
        }

        CacheMetrics.Miss("L1", "catalog");
        logger.LogInformation("Cache miss L1: {CacheKey}", key);

        try
        {
            var json = await distributed.GetStringAsync(key, ct);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var value = JsonSerializer.Deserialize<T>(json, JsonOptions);
                if (value is not null)
                {
                    CacheMetrics.Hit("L2", "catalog");
                    logger.LogInformation("Cache hit L2: {CacheKey}", key);
                    PutL1(key, value);
                    return value;
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis read failed for {CacheKey}", key);
        }

        CacheMetrics.Miss("L2", "catalog");
        logger.LogInformation("Cache miss L2: {CacheKey}", key);
        return default;
    }

    public async Task SetAsync<T>(string key, T value, CancellationToken ct)
    {
        PutL1(key, value);

        try
        {
            await distributed.SetStringAsync(
                key,
                JsonSerializer.Serialize(value, JsonOptions),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = L2Ttl
                },
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis write failed for {CacheKey}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct)
    {
        memory.Remove(key);

        try
        {
            await distributed.RemoveAsync(key, ct);
            logger.LogInformation(
                "Cache invalidated: {CacheKey}. Reason: data changed", key);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis invalidation failed for {CacheKey}", key);
        }
    }

    private void PutL1<T>(string key, T value)
    {
        memory.Set(key, value, new MemoryCacheEntryOptions
        {
            Size = 1,
            AbsoluteExpirationRelativeToNow = L1Ttl
        });
    }
}
