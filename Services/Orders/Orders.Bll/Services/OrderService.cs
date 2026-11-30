
using AutoMapper;
using Orders.Bll.DTOs;
using Orders.Dal.UnitOfWork;
using Orders.Domain.Entities;
using Orders.Domain.Enums;
using Orders.Domain.Exceptions;

namespace Orders.Bll.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OrderDto> CreateOrderAsync(
        CreateOrderDto dto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.OrderNumber))
            throw new BusinessRuleException(
                "Order number cannot be empty.");

        if (dto.CustomerId <= 0)
            throw new BusinessRuleException(
                "Invalid customer ID.");

        if (dto.TotalAmount <= 0)
            throw new BusinessRuleException(
                "Order total amount must be greater than zero.");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(
                dto.CustomerId,
                cancellationToken);

            if (customer is null)
                throw new BusinessRuleException(
                    "Customer was not found.");

            var order = _mapper.Map<Order>(dto);

            order.OrderDate = DateTime.UtcNow;
            order.CreatedAt = DateTime.UtcNow;
            order.Status = OrderStatus.New.ToString();
            order.IsDeleted = false;

            await _unitOfWork.Orders.AddAsync(
                order,
                cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<OrderDto>(order);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<OrderDto> GetOrderByIdAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(
            orderId,
            cancellationToken);

        if (order is null)
            throw new OrderNotFoundException(orderId);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(
            customerId,
            cancellationToken);

        if (customer is null)
            throw new BusinessRuleException(
                "Customer was not found.");

        var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(
            customerId,
            cancellationToken);

        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task ChangeOrderStatusAsync(
        int orderId,
        UpdateOrderStatusDto dto,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<OrderStatus>(
                dto.NewStatus,
                true,
                out var status))
        {
            throw new BusinessRuleException(
                "Invalid order status.");
        }

        var order = await _unitOfWork.Orders.GetByIdAsync(
            orderId,
            cancellationToken);

        if (order is null)
            throw new OrderNotFoundException(orderId);

        await _unitOfWork.Orders.ChangeStatusAsync(
            orderId,
            status.ToString(),
            dto.Comment,
            cancellationToken);
    }
}
