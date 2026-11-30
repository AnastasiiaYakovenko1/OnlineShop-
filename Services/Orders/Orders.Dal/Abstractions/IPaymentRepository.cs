
using Orders.Domain.Entities;

namespace Orders.Dal.Abstractions;

public interface IPaymentRepository : IGenericRepository<PaymentRecord>
{
    Task<PaymentRecord?> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);
}
