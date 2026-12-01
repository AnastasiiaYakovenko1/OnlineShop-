// Адаптуйте до Reviews.Application CQRS/MongoDB із ЛР №04.
using Grpc.Core;
using OnlineShop.Grpc.Reviews;

namespace Reviews.WebApi.Grpc;

public sealed class ReviewsGrpcService : ReviewsGrpc.ReviewsGrpcBase
{
    private readonly ILogger<ReviewsGrpcService> _logger;
    public ReviewsGrpcService(ILogger<ReviewsGrpcService> logger) => _logger = logger;

    public override Task<ReviewsReply> GetReviewsByProduct(GetReviewsRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Product id is required"));

        // TODO: викликати ваш query handler/repository та заповнити ReviewsReply.
        _logger.LogInformation("gRPC GetReviewsByProduct called for {ProductId}", request.ProductId);
        throw new RpcException(new Status(StatusCode.Unimplemented,
            "Replace template with the existing Reviews query handler"));
    }
}
