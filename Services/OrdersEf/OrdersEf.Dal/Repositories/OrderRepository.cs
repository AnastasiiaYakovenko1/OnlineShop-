using Microsoft.EntityFrameworkCore;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;
using OrdersEf.Dal.Specifications;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    // Eager Loading: Order, Details, Items and Products are fetched in one composed query.
    public Task<Order?> GetWithDetailsAsync(int id, CancellationToken ct = default)
        => Set.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Details)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.StatusHistory)
            .FirstOrDefaultAsync(o => o.OrderId == id && !o.IsDeleted, ct);

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(
        int page, int pageSize, string? status, int? customerId, string sortBy, string sortDir,
        CancellationToken ct = default)
    {
        var spec = new OrderSearchSpecification(page, pageSize, status, customerId, sortBy, sortDir);
        IQueryable<Order> query = Set.AsNoTracking();
        if (spec.Criteria is not null) query = query.Where(spec.Criteria);
        var total = await query.CountAsync(ct);
        if (spec.QueryTransform is not null) query = spec.QueryTransform(query);
        var items = await query.ToListAsync(ct);
        return (items, total);
    }
}
