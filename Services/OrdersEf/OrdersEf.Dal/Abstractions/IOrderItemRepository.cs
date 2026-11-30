using OrdersEf.Domain.Entities;
namespace OrdersEf.Dal.Abstractions;

public interface IOrderItemRepository : IGenericRepository<OrderItem>
{
    Task<IReadOnlyList<Product>> GetProductsPurchasedByCustomerAsync(int customerId, CancellationToken ct = default);
}
