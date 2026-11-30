using MongoDB.Driver;using Reviews.Domain.Entities;using Reviews.Infrastructure.Persistence;
namespace Reviews.Infrastructure.Seeding;
public sealed class RatingSeeder(MongoDbContext c):IDataSeeder
{public async Task SeedAsync(CancellationToken ct=default){if(await c.Ratings.EstimatedDocumentCountAsync(cancellationToken:ct)>0)return;await c.Ratings.InsertManyAsync(new[]{new Rating("PHONE-001","CUSTOMER-001",5),new Rating("LAPTOP-001","CUSTOMER-003",4)},cancellationToken:ct);}}
