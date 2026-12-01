using Catalog.Api.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace Catalog.Api;

public static class Lab06Registration
{
    public static void AddCatalogCaching(this IServiceCollection services)
    {
        services.AddMemoryCache(options => options.SizeLimit = 10_000);
        services.AddScoped<CatalogCache>();
    }
}
