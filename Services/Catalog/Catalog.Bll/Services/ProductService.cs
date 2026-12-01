
using Catalog.Bll.DTOs;
using Catalog.Bll.Services;
using Catalog.Dal.Data;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Bll.Implementations;

public class ProductService : IProductService
{
    private readonly CatalogDbContext _context;

    public ProductService(CatalogDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> GetAllAsync(
        CancellationToken ct = default)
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
                ImageUrl = p.ImageUrl
            })
            .ToListAsync(ct);
    }

    public async Task<ProductDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return product is null ? null : Map(product);
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken ct = default)
    {
        var product = new Product(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock,
            dto.Category,
            dto.ImageUrl);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);

        return Map(product);
    }

    public async Task<ProductDto?> UpdateAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return null;

        product.Update(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock,
            dto.Category,
            dto.ImageUrl);

        await _context.SaveChangesAsync(ct);

        return Map(product);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct = default)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);

        return true;
    }

    private static ProductDto Map(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            ImageUrl = product.ImageUrl
        };
    }
}
