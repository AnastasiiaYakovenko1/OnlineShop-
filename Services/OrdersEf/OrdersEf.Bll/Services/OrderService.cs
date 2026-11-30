using AutoMapper;
using OrdersEf.Bll.DTOs;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Domain.Entities;
using OrdersEf.Domain.Exceptions;

namespace OrdersEf.Bll.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    public OrderService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAsync(dto.CustomerId, ct);
        if (customer is null) throw new EntityNotFoundException("Customer", dto.CustomerId);
        var order = new Order(dto.OrderNumber, dto.CustomerId);
        await _uow.Orders.AddAsync(order, ct);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDetailsDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetWithDetailsAsync(id, ct);
        if (order is null) throw new EntityNotFoundException("Order", id);
        return _mapper.Map<OrderDetailsDto>(order);
    }

    public async Task<PagedResult<OrderDto>> GetListAsync(OrderQuery q, CancellationToken ct = default)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var result = await _uow.Orders.SearchAsync(page, pageSize, q.Status, q.CustomerId,
            q.SortBy, q.SortDir, ct);
        return new PagedResult<OrderDto>(_mapper.Map<List<OrderDto>>(result.Items), result.TotalCount, page, pageSize);
    }
}
