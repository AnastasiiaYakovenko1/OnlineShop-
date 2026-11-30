using MongoDB.Bson;using Reviews.Domain.Entities;
namespace Reviews.Domain.Interfaces;
public interface IReviewRepository{Task<Review?> GetByIdAsync(ObjectId id,CancellationToken ct=default);Task<bool> ExistsAsync(string productId,string customerId,CancellationToken ct=default);Task AddAsync(Review review,CancellationToken ct=default);Task UpdateAsync(Review review,CancellationToken ct=default);Task DeleteAsync(ObjectId id,int version,CancellationToken ct=default);}
