using Catalog.Api.Caching;
using Catalog.Bll.DTOs;
using Catalog.Bll.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(
    IProductService productService,
    CatalogCache cache) : ControllerBase
{
    private const string ListKey = "catalog:products:v1";

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(CancellationToken ct)
    {
        var products = await cache.GetAsync<List<ProductDto>>(ListKey, ct);
        if (products is null)
        {
            products = await productService.GetAllAsync(ct);
            await cache.SetAsync(ListKey, products, ct);
        }
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
    {
        var key = $"catalog:product:v1:{id}";
        var product = await cache.GetAsync<ProductDto>(key, ct);

        if (product is null)
        {
            product = await productService.GetByIdAsync(id, ct);
            if (product is null)
                return NotFound(new { message = $"Product with ID {id} was not found." });

            await cache.SetAsync(key, product, ct);
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductDto dto, CancellationToken ct)
    {
        try
        {
            var product = await productService.CreateAsync(dto, ct);
            await cache.RemoveAsync(ListKey, ct);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(
        int id, [FromBody] UpdateProductDto dto, CancellationToken ct)
    {
        try
        {
            var product = await productService.UpdateAsync(id, dto, ct);
            if (product is null)
                return NotFound(new { message = $"Product with ID {id} was not found." });

            await cache.RemoveAsync($"catalog:product:v1:{id}", ct);
            await cache.RemoveAsync(ListKey, ct);
            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await productService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Product with ID {id} was not found." });

        await cache.RemoveAsync($"catalog:product:v1:{id}", ct);
        await cache.RemoveAsync(ListKey, ct);
        return NoContent();
    }
}
