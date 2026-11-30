using MongoDB.Bson;
using MongoDB.Driver;
using Reviews.Application.Common.Interfaces;
using Reviews.Application.Common.Models;
using Reviews.Application.Reviews.Queries;
using Reviews.Domain.Entities;

namespace Reviews.Infrastructure.Persistence;

/// <summary>Read-side implementation. MongoDB returns only fields required by ReviewDto.</summary>
public sealed class ReviewQueries(MongoDbContext context) : IReviewQueries
{
    private readonly IMongoCollection<Review> _reviews = context.Reviews;

    public async Task<ReviewDto?> GetByIdAsync(string id, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out var objectId)) return null;

        return await _reviews
            .Find(review => review.Id == objectId)
            .Project(review => new ReviewDto(
                review.Id.ToString(), review.ProductId, review.CustomerId,
                review.Rating, review.Text, review.ProductSnapshot.Name,
                review.ProductSnapshot.PriceAtReview, review.ProductSnapshot.Category,
                review.Comments.Count, review.HelpfulVotes, review.IsPublished,
                review.Version, review.CreatedAt))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PagedResult<ReviewDto>> GetListAsync(
        string? productId, int page, int size, CancellationToken ct)
    {
        var filter = string.IsNullOrWhiteSpace(productId)
            ? Builders<Review>.Filter.Empty
            : Builders<Review>.Filter.Eq(review => review.ProductId, productId);

        var total = await _reviews.CountDocumentsAsync(filter, cancellationToken: ct);
        var items = await _reviews.Find(filter)
            .SortByDescending(review => review.CreatedAt)
            .Skip((page - 1) * size)
            .Limit(size)
            .Project(review => new ReviewDto(
                review.Id.ToString(), review.ProductId, review.CustomerId,
                review.Rating, review.Text, review.ProductSnapshot.Name,
                review.ProductSnapshot.PriceAtReview, review.ProductSnapshot.Category,
                review.Comments.Count, review.HelpfulVotes, review.IsPublished,
                review.Version, review.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ReviewDto>(items, total, page, size);
    }
}
