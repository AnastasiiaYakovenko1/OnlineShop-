using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Platform.Aggregator.Caching;

public sealed class AggregateCache(IDistributedCache cache, ILogger<AggregateCache> logger)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(45);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
    {
        try
        {
            var json = await cache.GetStringAsync(key, cancellationToken);
            if (json is null)
            {
                logger.LogInformation("Cache miss {CacheKey} {CacheLevel}", key, "Redis");
                return default;
            }

            logger.LogInformation("Cache hit {CacheKey} {CacheLevel}", key, "Redis");
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis read failed for {CacheKey}; continue without cache", key);
            return default;
        }
    }

    // Не викликати для відповіді з partialFailures.
    public async Task SetCompleteAsync<T>(string key, T value, CancellationToken cancellationToken)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, JsonOptions);
            await cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = Ttl
            }, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis write failed for {CacheKey}; response is still returned", key);
        }
    }
}
