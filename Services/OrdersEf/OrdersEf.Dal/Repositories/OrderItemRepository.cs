using Microsoft.EntityFrameworkCore;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Repositories;

public class OrderItemRepository : GenericRepository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext context) : base(context) { }

    // LINQ to Entities through the explicit M:N join entity OrderItems.
    public async Task<IReadOnlyList<Product>> GetProductsPurchasedByCustomerAsync(int customerId, CancellationToken ct = default)
        => await Set.Where(i => i.Order.CustomerId == customerId && !i.Order.IsDeleted)
            .Select(i => i.Product).Distinct().AsNoTracking().ToListAsync(ct);
}
