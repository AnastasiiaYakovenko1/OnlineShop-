
using Orders.Dal.Abstractions;
using Orders.Dal.Context;

namespace Orders.Dal.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly IDbSession _session;

    public IOrderRepository Orders { get; }

    public ICustomerRepository Customers { get; }

    public IPaymentRepository Payments { get; }

    public UnitOfWork(
        IDbSession session,
        IOrderRepository orders,
        ICustomerRepository customers,
        IPaymentRepository payments)
    {
        _session = session;
        Orders = orders;
        Customers = customers;
        Payments = payments;
    }

    public Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
        => _session.BeginTransactionAsync(cancellationToken);

    public Task CommitAsync(
        CancellationToken cancellationToken = default)
        => _session.CommitAsync(cancellationToken);

    public Task RollbackAsync(
        CancellationToken cancellationToken = default)
        => _session.RollbackAsync(cancellationToken);

    public ValueTask DisposeAsync()
        => ValueTask.CompletedTask;
}
