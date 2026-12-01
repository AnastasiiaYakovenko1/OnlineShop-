
using Catalog.Bll.Services;
using Catalog.Dal.Data;
using Catalog.Dal.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Dal.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogDal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("catalogdb")
            ?? configuration.GetConnectionString("CatalogDb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Catalog database connection string is not configured.");
        }

        services.AddDbContext<CatalogDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
