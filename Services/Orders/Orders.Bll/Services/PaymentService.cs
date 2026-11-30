
using AutoMapper;
using Orders.Bll.DTOs;
using Orders.Dal.UnitOfWork;
using Orders.Domain.Entities;
using Orders.Domain.Exceptions;

namespace Orders.Bll.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PaymentService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaymentDto> RegisterPaymentAsync(
        CreatePaymentDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.OrderId <= 0)
            throw new BusinessRuleException("Invalid order ID.");

        if (dto.Amount <= 0)
            throw new BusinessRuleException(
                "Payment amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
            throw new BusinessRuleException(
                "Payment method is required.");

        var allowedStatuses = new[]
        {
            "Pending", "Paid", "Failed", "Refunded"
        };

        if (!allowedStatuses.Contains(
            dto.PaymentStatus,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException(
                "Invalid payment status.");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(
                dto.OrderId, cancellationToken);

            if (order is null)
                throw new OrderNotFoundException(dto.OrderId);

            var existingPayment =
                await _unitOfWork.Payments.GetByOrderIdAsync(
                    dto.OrderId, cancellationToken);

            if (existingPayment is not null)
                throw new ConflictException(
                    "Payment for this order already exists.");

            var payment = new PaymentRecord
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = dto.PaymentStatus,
                TransactionCode = dto.TransactionCode,
                PaidAt = dto.PaymentStatus.Equals(
                    "Paid", StringComparison.OrdinalIgnoreCase)
                    ? DateTime.UtcNow
                    : null
            };

            await _unitOfWork.Payments.AddAsync(
                payment, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<PaymentDto>(payment);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(
                CancellationToken.None);
            throw;
        }
    }

    public async Task<PaymentDto?> GetPaymentByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        if (orderId <= 0)
            throw new BusinessRuleException("Invalid order ID.");

        var payment = await _unitOfWork.Payments.GetByOrderIdAsync(
            orderId, cancellationToken);

        return payment is null
            ? null
            : _mapper.Map<PaymentDto>(payment);
    }
}
