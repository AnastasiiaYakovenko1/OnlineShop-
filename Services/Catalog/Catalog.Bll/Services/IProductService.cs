
using Catalog.Bll.DTOs;

namespace Catalog.Bll.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default);

    Task<ProductDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<ProductDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken ct = default);

    Task<ProductDto?> UpdateAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken ct = default);
}
