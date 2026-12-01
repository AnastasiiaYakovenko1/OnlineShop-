using Catalog.Api.Protos;
using Catalog.Bll.Services;
using Grpc.Core;

namespace Catalog.Api.Grpc;

public sealed class CatalogGrpcService(IProductService products)
    : CatalogGrpc.CatalogGrpcBase
{
    public override async Task<ProductReply> GetProductById(
        ProductRequest request,
        ServerCallContext context)
    {
        var product = await products.GetByIdAsync(
            request.Id, context.CancellationToken);

        if (product is null)
            throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));

        return new ProductReply
        {
            Id = product.Id,
            Name = product.Name ?? "",
            Description = product.Description ?? "",
            Price = (double)product.Price,
            Stock = product.Stock,
            Category = product.Category ?? "",
            ImageUrl = product.ImageUrl ?? ""
        };
    }

    public override async Task<ProductListReply> GetProducts(
        EmptyRequest request,
        ServerCallContext context)
    {
        var productsList = await products.GetAllAsync(context.CancellationToken);
        var reply = new ProductListReply();

        foreach (var product in productsList)
        {
            reply.Products.Add(new ProductReply
            {
                Id = product.Id,
                Name = product.Name ?? "",
                Description = product.Description ?? "",
                Price = (double)product.Price,
                Stock = product.Stock,
                Category = product.Category ?? "",
                ImageUrl = product.ImageUrl ?? ""
            });
        }

        return reply;
    }
}
