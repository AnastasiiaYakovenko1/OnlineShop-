using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orders.Dal.Context;

namespace Orders.Api.HealthChecks;

public sealed class OrdersDatabaseHealthCheck : IHealthCheck
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrdersDatabaseHealthCheck(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return HealthCheckResult.Healthy("Orders SQL Server is reachable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Orders SQL Server health check failed.",
                ex);
        }
    }
}
