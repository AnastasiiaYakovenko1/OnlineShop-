using Microsoft.AspNetCore.Mvc;
using Orders.Api.Caching;
using Orders.Bll.DTOs;
using Orders.Bll.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    IOrderService orderService,
    OrdersCache cache) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(
        int id, CancellationToken ct)
    {
        var key = $"orders:order:v1:{id}";
        var order = await cache.GetAsync<OrderDto>(key, ct);

        if (order is null)
        {
            order = await orderService.GetOrderByIdAsync(id, ct);
            await cache.SetAsync(key, order, ct);
        }

        return Ok(order);
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetCustomerOrders(
        int customerId, CancellationToken ct)
    {
        var key = $"orders:customer:v1:{customerId}";
        var orders = await cache.GetAsync<List<OrderDto>>(key, ct);

        if (orders is null)
        {
            orders = (await orderService.GetCustomerOrdersAsync(customerId, ct)).ToList();
            await cache.SetAsync(key, orders, ct);
        }

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(
        [FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        var order = await orderService.CreateOrderAsync(dto, ct);
        await cache.RemoveAsync($"orders:customer:v1:{order.CustomerId}", ct);

        return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] UpdateOrderStatusDto dto, CancellationToken ct)
    {
        var order = await orderService.GetOrderByIdAsync(id, ct);
        await orderService.ChangeOrderStatusAsync(id, dto, ct);

        await cache.RemoveAsync($"orders:order:v1:{id}", ct);
        await cache.RemoveAsync($"orders:customer:v1:{order.CustomerId}", ct);

        return NoContent();
    }
}
