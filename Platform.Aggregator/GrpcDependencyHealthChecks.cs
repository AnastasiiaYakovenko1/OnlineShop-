using Grpc.Core;
using Grpc.Health.V1;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Platform.Aggregator;

public abstract class GrpcDependencyHealthCheck : IHealthCheck
{
    private readonly Health.HealthClient _client;

    protected GrpcDependencyHealthCheck(Health.HealthClient client)
    {
        _client = client;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.CheckAsync(
                new HealthCheckRequest { Service = "" },
                deadline: DateTime.UtcNow.AddSeconds(3),
                cancellationToken: cancellationToken);

            return response.Status == HealthCheckResponse.Types.ServingStatus.Serving
                ? HealthCheckResult.Healthy("gRPC service is serving.")
                : HealthCheckResult.Unhealthy("gRPC service is not serving.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("gRPC health check failed.", ex);
        }
    }
}

public sealed class CatalogGrpcHealthCheck : GrpcDependencyHealthCheck
{
    public CatalogGrpcHealthCheck(Grpc.Net.ClientFactory.GrpcClientFactory factory)
        : base(factory.CreateClient<Health.HealthClient>("catalog-health")) { }
}

public sealed class OrdersGrpcHealthCheck : GrpcDependencyHealthCheck
{
    public OrdersGrpcHealthCheck(Grpc.Net.ClientFactory.GrpcClientFactory factory)
        : base(factory.CreateClient<Health.HealthClient>("orders-health")) { }
}

public sealed class ReviewsGrpcHealthCheck : GrpcDependencyHealthCheck
{
    public ReviewsGrpcHealthCheck(Grpc.Net.ClientFactory.GrpcClientFactory factory)
        : base(factory.CreateClient<Health.HealthClient>("reviews-health")) { }
}