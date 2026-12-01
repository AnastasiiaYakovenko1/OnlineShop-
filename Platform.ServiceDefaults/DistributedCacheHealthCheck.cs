using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Platform.ServiceDefaults;

public sealed class DistributedCacheHealthCheck : IHealthCheck
{
    private readonly IDistributedCache _cache;

    public DistributedCacheHealthCheck(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _cache.GetAsync(
                "__onlineshop_health_check__",
                cancellationToken);

            return HealthCheckResult.Healthy("Redis is reachable.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return HealthCheckResult.Degraded(
                "Redis is unavailable. The service can continue without cache.",
                ex);
        }
    }
}
