using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrdersEf.Bll.Mapping;
using OrdersEf.Bll.Services;
using OrdersEf.Bll.Validation;

namespace OrdersEf.Bll;
public static class DependencyInjection
{
    public static IServiceCollection AddOrdersEfBll(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(OrderProfile));
        services.AddValidatorsFromAssemblyContaining<CreateOrderDtoValidator>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}
