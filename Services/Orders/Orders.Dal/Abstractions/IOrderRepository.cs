
using Orders.Domain.Entities;

namespace Orders.Dal.Abstractions;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default);

    Task ChangeStatusAsync(
        int orderId,
        string newStatus,
        string? comment = null,
        CancellationToken cancellationToken = default);
}
