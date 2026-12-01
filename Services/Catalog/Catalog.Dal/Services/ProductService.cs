using Catalog.Bll.DTOs;
using Catalog.Bll.Services;
using Catalog.Dal.Data;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Platform.Messaging;
using Platform.Messaging.Contracts;

namespace Catalog.Dal.Services;

public class ProductService : IProductService
{
    private readonly CatalogDbContext _context;
    private readonly IIntegrationEventPublisher _publisher;

    public ProductService(
        CatalogDbContext context,
        IIntegrationEventPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Products
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                Category = p.Category,
                ImageUrl = p.ImageUrl,
                SKU = p.SKU
            })
            .ToListAsync(ct);
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return product is null ? null : Map(product);
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductDto dto, CancellationToken ct = default)
    {
        var product = new Product(
            dto.Name, dto.Description, dto.Price, dto.Stock,
            dto.Category, dto.ImageUrl, dto.SKU);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);

        return Map(product);
    }

    public async Task<ProductDto?> UpdateAsync(
        int id, UpdateProductDto dto, CancellationToken ct = default)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return null;

        var oldName = product.Name;
        var oldPrice = product.Price;
        var oldSku = product.SKU;

        product.Update(
            dto.Name, dto.Description, dto.Price, dto.Stock,
            dto.Category, dto.ImageUrl, dto.SKU);

        await _context.SaveChangesAsync(ct);

        if (oldName != product.Name || oldSku != product.SKU)
        {
            await _publisher.PublishAsync(
                new ProductRenamedEvent
                {
                    ProductId = product.Id,
                    SKU = product.SKU,
                    OldName = oldName,
                    NewName = product.Name
                },
                MessagingTopology.ProductRenamed,
                ct);
        }

        if (oldPrice != product.Price)
        {
            await _publisher.PublishAsync(
                new ProductPriceChangedEvent
                {
                    ProductId = product.Id,
                    SKU = product.SKU,
                    ProductName = product.Name,
                    OldPrice = oldPrice,
                    NewPrice = product.Price,
                    IsAvailable = product.Stock > 0
                },
                MessagingTopology.ProductPriceChanged,
                ct);
        }

        return Map(product);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    private static ProductDto Map(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        Category = product.Category,
        ImageUrl = product.ImageUrl,
        SKU = product.SKU
    };
}