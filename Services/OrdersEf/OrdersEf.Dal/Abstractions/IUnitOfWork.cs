namespace OrdersEf.Dal.Abstractions;

public interface IUnitOfWork
{
    IOrderRepository Orders { get; }
    ICustomerRepository Customers { get; }
    IOrderItemRepository OrderItems { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
