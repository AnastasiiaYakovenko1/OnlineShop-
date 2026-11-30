
using AutoMapper;
using Orders.Bll.DTOs;
using Orders.Domain.Entities;

namespace Orders.Bll.Mapping;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderDto>();

        CreateMap<CreateOrderDto, Order>()
            .ForMember(
                destination => destination.OrderId,
                options => options.Ignore())
            .ForMember(
                destination => destination.OrderDate,
                options => options.Ignore())
            .ForMember(
                destination => destination.Status,
                options => options.Ignore())
            .ForMember(
                destination => destination.CreatedAt,
                options => options.Ignore())
            .ForMember(
                destination => destination.UpdatedAt,
                options => options.Ignore())
            .ForMember(
                destination => destination.IsDeleted,
                options => options.Ignore())
            .ForMember(
                destination => destination.RowVersion,
                options => options.Ignore());
    }
}
