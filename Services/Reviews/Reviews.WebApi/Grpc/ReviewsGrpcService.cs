using Grpc.Core;
using Reviews.Application.Common.Interfaces;
using Reviews.WebApi.Protos;

namespace Reviews.WebApi.Grpc;

public sealed class ReviewsGrpcService(IReviewQueries reviews)
    : ReviewsGrpc.ReviewsGrpcBase
{
    public override async Task<ReviewsReply> GetReviewsByProduct(
        ReviewsRequest request,
        ServerCallContext context)
    {
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : Math.Min(request.PageSize, 100);

        var result = await reviews.GetListAsync(
            request.ProductId,
            page,
            pageSize,
            context.CancellationToken);

        var reply = new ReviewsReply
        {
            TotalCount = (int)Math.Min(result.TotalCount, int.MaxValue),
            Page = result.Page,
            PageSize = result.PageSize
        };

        foreach (var review in result.Items)
        {
            reply.Reviews.Add(new ReviewItem
            {
                Id = review.Id,
                ProductId = review.ProductId,
                CustomerId = review.CustomerId,
                Rating = review.Rating,
                Text = review.Text,
                ProductName = review.ProductName,
                PriceAtReview = (double)review.PriceAtReview,
                Category = review.Category,
                CommentsCount = review.CommentsCount,
                HelpfulVotes = review.HelpfulVotes,
                IsPublished = review.IsPublished,
                Version = review.Version,
                CreatedAt = review.CreatedAt.ToString("O")
            });
        }

        return reply;
    }
}
