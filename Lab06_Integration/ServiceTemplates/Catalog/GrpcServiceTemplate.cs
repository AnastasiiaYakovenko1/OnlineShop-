// Адаптуйте до вашого ProductService/DTO з ЛР №03.
using Grpc.Core;
using OnlineShop.Grpc.Catalog;

namespace Catalog.Api.Grpc;

public sealed class CatalogGrpcService : CatalogGrpc.CatalogGrpcBase
{
    private readonly ILogger<CatalogGrpcService> _logger;
    public CatalogGrpcService(ILogger<CatalogGrpcService> logger) => _logger = logger;

    public override Task<ProductReply> GetProduct(GetProductRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Product id is required"));

        // TODO: викликати ваш IProductService.GetByIdAsync та замапити DTO.
        _logger.LogInformation("gRPC GetProduct called for {ProductId}", request.Id);
        throw new RpcException(new Status(StatusCode.NotFound,
            "Replace template with the existing Catalog BLL lookup"));
    }
}
