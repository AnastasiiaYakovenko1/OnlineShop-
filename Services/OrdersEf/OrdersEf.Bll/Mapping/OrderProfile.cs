using AutoMapper;
using OrdersEf.Bll.DTOs;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Bll.Mapping;
public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>();
        CreateMap<Order, OrderDetailsDto>()
            .ForCtorParam("CustomerName", o => o.MapFrom(s => s.Customer.FirstName + " " + s.Customer.LastName))
            .ForCtorParam("RecipientName", o => o.MapFrom(s => s.Details == null ? null : s.Details.RecipientName))
            .ForCtorParam("DeliveryAddress", o => o.MapFrom(s => s.Details == null ? null : s.Details.DeliveryAddress))
            .ForCtorParam("City", o => o.MapFrom(s => s.Details == null ? null : s.Details.City))
            .ForCtorParam("Items", o => o.MapFrom(s => s.Items.Select(i => new OrderLineDto(i.ProductId, i.Product.ProductName, i.Quantity, i.UnitPrice)).ToList()));
    }
}
