using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;
using OrdersEf.Dal.UnitOfWork;

namespace OrdersEf.Dal;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersEfDal(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("OrdersEfDatabase")
            ?? throw new InvalidOperationException("Connection string 'OrdersEfDatabase' was not found.");
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString,
            sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
