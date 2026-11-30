using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;
using OrdersEf.Dal.Repositories;

namespace OrdersEf.Dal.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public IOrderRepository Orders { get; }
    public ICustomerRepository Customers { get; }
    public IOrderItemRepository OrderItems { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Orders = new OrderRepository(context);
        Customers = new CustomerRepository(context);
        OrderItems = new OrderItemRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
