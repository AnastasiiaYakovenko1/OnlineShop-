using Microsoft.Extensions.DependencyInjection;

namespace Platform.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformMessaging(
        this IServiceCollection services)
    {
        services.AddSingleton<RabbitMqConnection>();
        services.AddSingleton<IIntegrationEventPublisher, RabbitMqEventPublisher>();
        services.AddHealthChecks().AddCheck<RabbitMqHealthCheck>("rabbitmq", tags: new[] { "ready" });

        return services;
    }
}