
using Orders.Bll.DTOs;

namespace Orders.Bll.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(
        CreateOrderDto dto,
        CancellationToken cancellationToken = default);

    Task<OrderDto> GetOrderByIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(
        int customerId,
        CancellationToken cancellationToken = default);

    Task ChangeOrderStatusAsync(
        int orderId,
        UpdateOrderStatusDto dto,
        CancellationToken cancellationToken = default);
}
