
using Microsoft.Extensions.DependencyInjection;
using Orders.Dal.Abstractions;
using Orders.Dal.Context;
using Orders.Dal.Repositories;
using Orders.Dal.UnitOfWork;

namespace Orders.Dal.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersDal(
        this IServiceCollection services)
    {
        // Реєстрація підключення до бази даних
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Спільна сесія для всіх репозиторіїв у межах одного запиту
        services.AddScoped<IDbSession, DbSession>();

        // Dapper-репозиторії
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        // ADO.NET-репозиторій
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

