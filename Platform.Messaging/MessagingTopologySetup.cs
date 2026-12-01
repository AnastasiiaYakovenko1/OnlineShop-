using RabbitMQ.Client;

namespace Platform.Messaging;

public static class MessagingTopologySetup
{
    public static async Task ConfigureAsync(
        IChannel channel,
        CancellationToken cancellationToken = default)
    {
        await channel.ExchangeDeclareAsync(
            exchange: MessagingTopology.Exchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await DeclareConsumerQueueAsync(
            channel,
            MessagingTopology.OrdersQueue,
            MessagingTopology.OrdersDeadLetterExchange,
            MessagingTopology.OrdersDeadLetterQueue,
            cancellationToken);

        await DeclareConsumerQueueAsync(
            channel,
            MessagingTopology.ReviewsQueue,
            MessagingTopology.ReviewsDeadLetterExchange,
            MessagingTopology.ReviewsDeadLetterQueue,
            cancellationToken);
    }

    private static async Task DeclareConsumerQueueAsync(
        IChannel channel,
        string queue,
        string deadLetterExchange,
        string deadLetterQueue,
        CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(
            exchange: deadLetterExchange,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        var arguments = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = deadLetterExchange,
            ["x-dead-letter-routing-key"] = deadLetterQueue
        };

        await channel.QueueDeclareAsync(
            queue: queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: arguments,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: queue,
            exchange: MessagingTopology.Exchange,
            routingKey: MessagingTopology.ProductPriceChanged,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: queue,
            exchange: MessagingTopology.Exchange,
            routingKey: MessagingTopology.ProductRenamed,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: deadLetterQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: deadLetterQueue,
            exchange: deadLetterExchange,
            routingKey: deadLetterQueue,
            cancellationToken: cancellationToken);
    }
}