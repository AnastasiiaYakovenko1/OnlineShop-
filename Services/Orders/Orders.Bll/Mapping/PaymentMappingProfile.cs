
using AutoMapper;
using Orders.Bll.DTOs;
using Orders.Domain.Entities;

namespace Orders.Bll.Mapping;

public class PaymentMappingProfile : Profile
{
    public PaymentMappingProfile()
    {
        CreateMap<PaymentRecord, PaymentDto>();
    }
}
