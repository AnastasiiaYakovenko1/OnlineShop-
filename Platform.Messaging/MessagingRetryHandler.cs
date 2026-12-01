using System.Globalization;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Platform.Messaging;

public static class MessagingRetryHandler
{
    public static async Task RetryOrDeadLetterAsync(
        IChannel channel,
        BasicDeliverEventArgs ea,
        ILogger logger,
        string consumerName,
        CancellationToken cancellationToken)
    {
        var headers = ea.BasicProperties.Headers;
        var retryCount = 0;

        if (headers != null &&
            headers.TryGetValue("x-retry-count", out var value))
        {
            try
            {
                retryCount = value switch
                {
                    byte[] bytes => int.Parse(
                        System.Text.Encoding.UTF8.GetString(bytes),
                        CultureInfo.InvariantCulture),
                    _ => Convert.ToInt32(value, CultureInfo.InvariantCulture)
                };
            }
            catch
            {
                retryCount = 0;
            }
        }

        if (retryCount >= MessagingTopology.MaxRetryCount)
        {
            await channel.BasicNackAsync(
                ea.DeliveryTag, false, false, cancellationToken);

            logger.LogError(
                "Message sent to DLQ. Consumer: {Consumer}, MessageId: {MessageId}, Retries: {Retries}",
                consumerName, ea.BasicProperties.MessageId, retryCount);

            return;
        }

        var newHeaders = headers == null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(headers);

        newHeaders["x-retry-count"] = retryCount + 1;

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = ea.BasicProperties.ContentType,
            Type = ea.BasicProperties.Type,
            MessageId = ea.BasicProperties.MessageId,
            CorrelationId = ea.BasicProperties.CorrelationId,
            Headers = newHeaders
        };

        await channel.BasicPublishAsync(
            exchange: MessagingTopology.Exchange,
            routingKey: ea.RoutingKey,
            mandatory: false,
            basicProperties: properties,
            body: ea.Body,
            cancellationToken: cancellationToken);

        await channel.BasicAckAsync(
            ea.DeliveryTag, false, cancellationToken);

        logger.LogWarning(
            "Message retry scheduled. Consumer: {Consumer}, MessageId: {MessageId}, Retry: {Retry}",
            consumerName, ea.BasicProperties.MessageId, retryCount + 1);
    }
}