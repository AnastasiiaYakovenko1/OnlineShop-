using Catalog.Dal.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Catalog.Api.HealthChecks;

public sealed class CatalogDatabaseHealthCheck : IHealthCheck
{
    private readonly CatalogDbContext _db;

    public CatalogDatabaseHealthCheck(CatalogDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _db.Database.CanConnectAsync(cancellationToken);

            return canConnect
                ? HealthCheckResult.Healthy("Catalog SQL Server is reachable.")
                : HealthCheckResult.Unhealthy("Catalog SQL Server is unavailable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Catalog SQL Server health check failed.",
                ex);
        }
    }
}
