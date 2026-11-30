using MongoDB.Bson;using MongoDB.Driver;using Reviews.Domain.Entities;using Reviews.Domain.Exceptions;using Reviews.Domain.Interfaces;
namespace Reviews.Infrastructure.Persistence;
public sealed class ReviewRepository(MongoDbContext c):IReviewRepository
{
 private readonly IMongoCollection<Review> _r=c.Reviews;
 public Task<Review?> GetByIdAsync(ObjectId id,CancellationToken ct=default)=>_r.Find(x=>x.Id==id).FirstOrDefaultAsync(ct);
 public Task<bool> ExistsAsync(string p,string u,CancellationToken ct=default)=>_r.Find(x=>x.ProductId==p&&x.CustomerId==u).AnyAsync(ct);
 public Task AddAsync(Review r,CancellationToken ct=default)=>_r.InsertOneAsync(r,cancellationToken:ct);
 public async Task UpdateAsync(Review r,CancellationToken ct=default){var expected=r.Version;r.BumpVersion();var result=await _r.ReplaceOneAsync(x=>x.Id==r.Id&&x.Version==expected,r,cancellationToken:ct);if(result.MatchedCount==0)throw new ConflictException("Review version conflict");}
 public async Task DeleteAsync(ObjectId id,int version,CancellationToken ct=default){var result=await _r.DeleteOneAsync(x=>x.Id==id&&x.Version==version,ct);if(result.DeletedCount==0){if(!await _r.Find(x=>x.Id==id).AnyAsync(ct))throw new NotFoundException("Review not found");throw new ConflictException("Review version conflict");}}
}
