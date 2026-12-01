using Microsoft.Extensions.DependencyInjection;

namespace Platform.Aggregator;

public static class Lab06Registration
{
    // Викликати з Program.cs після builder.AddServiceDefaults().
    public static void AddLab06Infrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Redis connection string надходить від Aspire через WithReference(redis).
        var redisConnection = configuration.GetConnectionString("redis");
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "OnlineShop:";
            });
        }
        else
        {
            // Локальний fallback для запуску поза Aspire.
            services.AddDistributedMemoryCache();
        }
    }
}
