using OrdersEf.Domain.Entities;
namespace OrdersEf.Dal.Abstractions;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(
        int page, int pageSize, string? status, int? customerId, string sortBy, string sortDir,
        CancellationToken ct = default);
}
