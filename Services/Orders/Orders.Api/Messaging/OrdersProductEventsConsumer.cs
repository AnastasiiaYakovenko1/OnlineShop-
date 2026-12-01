using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Platform.Messaging;
using Platform.Messaging.Contracts;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Orders.Api.Messaging;

public sealed class OrdersProductEventsConsumer : BackgroundService
{
    private readonly RabbitMqConnection _connection;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrdersProductEventsConsumer> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OrdersProductEventsConsumer(
        RabbitMqConnection connection,
        IConfiguration configuration,
        ILogger<OrdersProductEventsConsumer> logger)
    {
        _connection = connection;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionString =
            _configuration.GetConnectionString("ordersdb")
            ?? _configuration.GetConnectionString("OrdersDatabase")
            ?? throw new InvalidOperationException(
                "Orders database connection string was not found.");

        await EnsureProcessedEventsTableAsync(connectionString, stoppingToken);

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
                var body = ea.Body.ToArray();

                await ProcessEventAsync(
                    connectionString,
                    eventType,
                    body,
                    stoppingToken);

                await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);

                _logger.LogInformation(
                    "Orders processed integration event {EventType}, MessageId {MessageId}",
                    eventType,
                    ea.BasicProperties.MessageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Orders failed to process message {MessageId}",
                    ea.BasicProperties.MessageId);

                // Тимчасове повторне доставлення.
                // Обмежені retry та DLQ будуть додані спільним механізмом.
                await MessagingRetryHandler.RetryOrDeadLetterAsync(channel, ea, _logger, "Orders", stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: MessagingTopology.OrdersQueue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "Orders consumer started. Queue: {Queue}",
            MessagingTopology.OrdersQueue);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Orders consumer is stopping.");
        }
    }

    private static async Task EnsureProcessedEventsTableAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            IF OBJECT_ID(N'dbo.ProcessedEvents', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.ProcessedEvents
                (
                    EventId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    EventType NVARCHAR(200) NOT NULL,
                    ProcessedAt DATETIME2 NOT NULL
                        CONSTRAINT DF_ProcessedEvents_ProcessedAt
                        DEFAULT SYSUTCDATETIME()
                );
            END;
            """;

        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task ProcessEventAsync(
        string connectionString,
        string eventType,
        byte[] body,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            Guid eventId;

            if (eventType == nameof(ProductPriceChangedEvent))
            {
                var message = JsonSerializer.Deserialize<ProductPriceChangedEvent>(
                    body, JsonOptions)
                    ?? throw new InvalidOperationException("Invalid price event.");

                eventId = message.EventId;

                await RegisterEventAsync(
                    connection, transaction, eventId, eventType, cancellationToken);

                const string sql = """
                    UPDATE dbo.Products
                    SET Price = @NewPrice,
                        IsAvailable = @IsAvailable,
                        UpdatedAt = SYSUTCDATETIME()
                    WHERE ProductId = @ProductId;
                    """;

                await using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@NewPrice", message.NewPrice);
                command.Parameters.AddWithValue("@IsAvailable", message.IsAvailable);
                command.Parameters.AddWithValue("@ProductId", message.ProductId);

                var affected = await command.ExecuteNonQueryAsync(cancellationToken);

                if (affected == 0)
                    throw new InvalidOperationException(
                        $"Product {message.ProductId} was not found in Orders.");
            }
            else if (eventType == nameof(ProductRenamedEvent))
            {
                var message = JsonSerializer.Deserialize<ProductRenamedEvent>(
                    body, JsonOptions)
                    ?? throw new InvalidOperationException("Invalid rename event.");

                eventId = message.EventId;

                await RegisterEventAsync(
                    connection, transaction, eventId, eventType, cancellationToken);

                const string sql = """
                    UPDATE dbo.Products
                    SET ProductName = @ProductName,
                        UpdatedAt = SYSUTCDATETIME()
                    WHERE ProductId = @ProductId;
                    """;

                await using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@ProductName", message.NewName);
                command.Parameters.AddWithValue("@ProductId", message.ProductId);

                var affected = await command.ExecuteNonQueryAsync(cancellationToken);

                if (affected == 0)
                    throw new InvalidOperationException(
                        $"Product {message.ProductId} was not found in Orders.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unsupported integration event: {eventType}");
            }

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation(
                "Integration event {EventId} ({EventType}) committed",
                eventId,
                eventType);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // EventId вже є в ProcessedEvents: повторна доставка.
            await transaction.RollbackAsync(cancellationToken);

            _logger.LogInformation(
                "Duplicate integration event ignored: {EventType}",
                eventType);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task RegisterEventAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        Guid eventId,
        string eventType,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.ProcessedEvents (EventId, EventType)
            VALUES (@EventId, @EventType);
            """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EventId", eventId);
        command.Parameters.AddWithValue("@EventType", eventType);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}