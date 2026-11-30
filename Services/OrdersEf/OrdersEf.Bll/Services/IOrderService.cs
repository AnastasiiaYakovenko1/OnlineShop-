using OrdersEf.Bll.DTOs;
namespace OrdersEf.Bll.Services;
public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken ct = default);
    Task<OrderDetailsDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<OrderDto>> GetListAsync(OrderQuery query, CancellationToken ct = default);
}
