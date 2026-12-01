using Platform.Messaging.Contracts;

namespace Platform.Messaging;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<TEvent>(
        TEvent integrationEvent,
        string routingKey,
        CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent;
}