using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Platform.Messaging;
using Platform.Messaging.Contracts;
using Reviews.Infrastructure.Persistence;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Reviews.WebApi.Messaging;

public sealed class ReviewsProductEventsConsumer : BackgroundService
{
    private readonly RabbitMqConnection _connection;
    private readonly MongoDbContext _mongo;
    private readonly ILogger<ReviewsProductEventsConsumer> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private IMongoCollection<BsonDocument> ProcessedEvents =>
        _mongo.Database.GetCollection<BsonDocument>("processedEvents");

    public ReviewsProductEventsConsumer(
        RabbitMqConnection connection,
        MongoDbContext mongo,
        ILogger<ReviewsProductEventsConsumer> logger)
    {
        _connection = connection;
        _mongo = mongo;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ProcessedEvents.Indexes.CreateOneAsync(
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending("eventId"),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: stoppingToken);

        var connection = await _connection.GetConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await MessagingTopologySetup.ConfigureAsync(channel, stoppingToken);
        await channel.BasicQosAsync(0, 1, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            ActivityContext parentContext = default;
            var headers = ea.BasicProperties.Headers;

            if (headers != null &&
                headers.TryGetValue("traceparent", out var traceParentValue))
            {
                var traceParent = traceParentValue is byte[] bytes
                    ? Encoding.UTF8.GetString(bytes)
                    : traceParentValue?.ToString();

                if (!string.IsNullOrWhiteSpace(traceParent))
                {
                    ActivityContext.TryParse(
                        traceParent, null, out parentContext);
                }
            }

            using var activity = MessagingDiagnostics.ActivitySource.StartActivity(
                "rabbitmq.process",
                ActivityKind.Consumer,
                parentContext);

            activity?.SetTag("messaging.system", "rabbitmq");
            activity?.SetTag("messaging.destination", ea.RoutingKey);
            activity?.SetTag("messaging.message.id", ea.BasicProperties.MessageId);

            try
            {
                var eventType = ea.BasicProperties.Type;

                if (eventType == nameof(ProductRenamedEvent))
                {
                    var message =
                        JsonSerializer.Deserialize<ProductRenamedEvent>(
                            ea.Body.ToArray(), JsonOptions)
                        ?? throw new InvalidOperationException(
                            "Invalid ProductRenamedEvent.");

                    await ProcessRenameAsync(message, stoppingToken);
                }
                else if (eventType != nameof(ProductPriceChangedEvent))
                {
                    throw new InvalidOperationException(
                        $"Unsupported event type: {eventType}");
                }

                await channel.BasicAckAsync(
                    ea.DeliveryTag, false, stoppingToken);

                _logger.LogInformation(
                    "Reviews processed event {EventType}, MessageId {MessageId}",
                    eventType,
                    ea.BasicProperties.MessageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Reviews failed to process message {MessageId}",
                    ea.BasicProperties.MessageId);

                await MessagingRetryHandler.RetryOrDeadLetterAsync(channel, ea, _logger, "Reviews", stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: MessagingTopology.ReviewsQueue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "Reviews consumer started. Queue: {Queue}",
            MessagingTopology.ReviewsQueue);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Reviews consumer is stopping.");
        }
    }

    private async Task ProcessRenameAsync(
        ProductRenamedEvent message,
        CancellationToken cancellationToken)
    {
        var filter = Builders<Reviews.Domain.Entities.Review>.Filter
            .Eq(x => x.ProductId, message.ProductId.ToString());

        var update = Builders<Reviews.Domain.Entities.Review>.Update
            .Set("productSnapshot.name", message.NewName);

        var result = await _mongo.Reviews.UpdateManyAsync(
            filter,
            update,
            cancellationToken: cancellationToken);


        var eventDocument = new BsonDocument
        {
            { "eventId", message.EventId.ToString() },
            { "eventType", nameof(ProductRenamedEvent) },
            { "processedAt", DateTime.UtcNow }
        };

        try
        {
            await ProcessedEvents.InsertOneAsync(
                eventDocument,
                cancellationToken: cancellationToken);
        }
        catch (MongoWriteException ex)
            when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            _logger.LogInformation(
                "Duplicate Reviews event ignored: {EventId}",
                message.EventId);
            return;
        }
_logger.LogInformation(
            "Product renamed in Reviews. EventId: {EventId}, ProductId: {ProductId}, UpdatedReviews: {Count}, CorrelationId: {CorrelationId}",
            message.EventId,
            message.ProductId,
            result.ModifiedCount,
            message.CorrelationId);
    }
}