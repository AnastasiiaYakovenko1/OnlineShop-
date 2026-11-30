using MongoDB.Driver;using Reviews.Domain.Entities;using Reviews.Infrastructure.Persistence;
namespace Reviews.Infrastructure.Seeding;
public sealed class DiscussionSeeder(MongoDbContext c):IDataSeeder
{public async Task SeedAsync(CancellationToken ct=default){if(await c.Discussions.EstimatedDocumentCountAsync(cancellationToken:ct)>0)return;var review=await c.Reviews.Find(Builders<Review>.Filter.Empty).FirstOrDefaultAsync(ct);var d=new Discussion("PHONE-001","Обговорення Samsung Galaxy S24","CUSTOMER-001",review?.Id);d.AddMessage("CUSTOMER-001","Як працює батарея?");await c.Discussions.InsertOneAsync(d,cancellationToken:ct);}}
