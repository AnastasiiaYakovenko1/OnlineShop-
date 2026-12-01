using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;
using Reviews.Infrastructure.Persistence;

namespace Reviews.WebApi.HealthChecks;

public sealed class ReviewsMongoHealthCheck : IHealthCheck
{
    private readonly MongoDbContext _db;

    public ReviewsMongoHealthCheck(MongoDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new BsonDocumentCommand<BsonDocument>(
                new BsonDocument("ping", 1));

            await _db.Database.RunCommandAsync(
                command,
                cancellationToken: cancellationToken);

            return HealthCheckResult.Healthy("Reviews MongoDB is reachable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Reviews MongoDB health check failed.",
                ex);
        }
    }
}
