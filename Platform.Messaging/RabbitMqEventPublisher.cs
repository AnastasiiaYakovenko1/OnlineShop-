using System.Diagnostics;
using System.Text.Json;
using Platform.Messaging.Contracts;
using RabbitMQ.Client;

namespace Platform.Messaging;

public sealed class RabbitMqEventPublisher : IIntegrationEventPublisher
{
    private readonly RabbitMqConnection _connection;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public RabbitMqEventPublisher(RabbitMqConnection connection)
    {
        _connection = connection;
    }

    public async Task PublishAsync<TEvent>(
        TEvent integrationEvent,
        string routingKey,
        CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        using var activity = MessagingDiagnostics.ActivitySource.StartActivity("rabbitmq.publish", ActivityKind.Producer);
        activity?.SetTag("messaging.system", "rabbitmq");
        activity?.SetTag("messaging.destination", routingKey);
        var connection = await _connection.GetConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await MessagingTopologySetup.ConfigureAsync(channel, cancellationToken);

        var body = JsonSerializer.SerializeToUtf8Bytes(
            integrationEvent,
            integrationEvent.GetType(),
            JsonOptions);

        var properties = new BasicProperties
        {
            Persistent = true,
            MessageId = integrationEvent.EventId.ToString(),
            Type = integrationEvent.GetType().Name,
            ContentType = "application/json",
            Headers = new Dictionary<string, object?>
            {
                ["x-correlation-id"] = integrationEvent.CorrelationId,
                ["traceparent"] = Activity.Current?.Id ?? string.Empty
            }
        };

        await channel.BasicPublishAsync(
            exchange: MessagingTopology.Exchange,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);
    }
}