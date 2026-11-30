
using Orders.Bll.DTOs;

namespace Orders.Bll.Services;

public interface IPaymentService
{
    Task<PaymentDto> RegisterPaymentAsync(
        CreatePaymentDto dto,
        CancellationToken cancellationToken = default);

    Task<PaymentDto?> GetPaymentByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);
}
