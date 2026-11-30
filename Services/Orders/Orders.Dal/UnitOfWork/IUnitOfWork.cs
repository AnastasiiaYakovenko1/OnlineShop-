
using Orders.Dal.Abstractions;

namespace Orders.Dal.UnitOfWork;

public interface IUnitOfWork : IAsyncDisposable
{
    IOrderRepository Orders { get; }

    ICustomerRepository Customers { get; }

    IPaymentRepository Payments { get; }

    Task BeginTransactionAsync(
        CancellationToken cancellationToken = default);

    Task CommitAsync(
        CancellationToken cancellationToken = default);

    Task RollbackAsync(
        CancellationToken cancellationToken = default);
}
