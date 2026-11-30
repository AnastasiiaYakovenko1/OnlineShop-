
using Microsoft.Extensions.DependencyInjection;
using Orders.Bll.Mapping;
using Orders.Bll.Services;

namespace Orders.Bll.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersBll(
        this IServiceCollection services)
    {
        services.AddAutoMapper(
            typeof(OrderMappingProfile),
            typeof(PaymentMappingProfile));

        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
