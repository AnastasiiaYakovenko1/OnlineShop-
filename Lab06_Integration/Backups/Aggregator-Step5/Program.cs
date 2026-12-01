
using System.Diagnostics;
using System.Text.Json;
using Platform.Aggregator.Clients;
using Platform.Aggregator.Models;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Спільні налаштування платформи.
builder.AddServiceDefaults();

// Реєстрація HTTP-клієнтів мікросервісів.
// Correlation ID та Service Discovery налаштовуються через ServiceDefaults.
builder.Services.AddHttpClient<OrdersClient>(client =>
{
    client.BaseAddress = new Uri("https+http://orders-api/");
});

builder.Services.AddHttpClient<CatalogClient>(client =>
{
    client.BaseAddress = new Uri("https+http://catalog-api/");
});

builder.Services.AddHttpClient<ReviewsClient>(client =>
{
    client.BaseAddress = new Uri("https+http://reviews-api/");
});

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.MapDefaultEndpoints();

// Отримання повної інформації про замовлення.
app.MapGet("/api/aggregator/orders/{id}", async (
    string id,
    OrdersClient orders,
    CatalogClient catalog,
    ReviewsClient reviews,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    using var activity = OnlineShopDiagnostics.ActivitySource.StartActivity(
        "aggregator.full-order",
        ActivityKind.Internal);

    activity?.SetTag("order.id", id);

    var started = Stopwatch.GetTimestamp();
    var failures = new List<string>();

    // Отримуємо замовлення.
    var order = await SafeAsync(
        "orders",
        () => orders.GetOrderAsync(id, cancellationToken),
        failures,
        logger,
        cancellationToken);

    // Визначаємо ID товарів у замовленні.
    var productIds = ExtractProductIds(order).ToArray();

    // Незалежні запити до Catalog та Reviews виконуються паралельно.
    var productTasks = productIds.Select(productId =>
        SafeAsync(
            $"catalog product {productId}",
            () => catalog.GetProductAsync(productId, cancellationToken),
            failures,
            logger,
            cancellationToken))
        .ToArray();

    var reviewTasks = productIds.Select(productId =>
        SafeAsync(
            $"reviews for product {productId}",
            () => reviews.GetReviewsAsync(productId, cancellationToken),
            failures,
            logger,
            cancellationToken))
        .ToArray();

    await Task.WhenAll(
        productTasks.Cast<Task>().Concat(reviewTasks));

    var products = productTasks
        .Where(task => task.Result.HasValue)
        .Select(task => task.Result!.Value)
        .ToArray();

    var reviewResults = reviewTasks
        .Where(task => task.Result.HasValue)
        .Select(task => task.Result!.Value)
        .ToArray();

    logger.LogInformation(
        "Aggregator composed order {OrderId} in {DurationMs} ms; partial failures: {FailureCount}",
        id,
        Stopwatch.GetElapsedTime(started).TotalMilliseconds,
        failures.Count);

    return Results.Ok(
        new FullOrderDto(order, products, reviewResults, failures));
});

app.Run();

// Витягування ID товарів із відповіді Orders.
static IEnumerable<string> ExtractProductIds(JsonElement? order)
{
    if (order is not { ValueKind: JsonValueKind.Object } value)
        return [];

    if (!TryGet(value, "items", out var items) &&
        !TryGet(value, "orderItems", out items) &&
        !TryGet(value, "orderDetails", out items))
        return [];

    if (items.ValueKind != JsonValueKind.Array)
        return [];

    return items.EnumerateArray()
        .Select(item =>
        {
            if (TryGet(item, "productId", out var id) ||
                TryGet(item, "ProductId", out id))
                return id.ToString();

            return null;
        })
        .Where(id => !string.IsNullOrWhiteSpace(id))
        .Select(id => id!)
        .Distinct(StringComparer.OrdinalIgnoreCase);
}

// Пошук властивості JSON без залежності від регістру.
static bool TryGet(
    JsonElement element,
    string name,
    out JsonElement value)
{
    if (element.ValueKind == JsonValueKind.Object)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(
                property.Name,
                name,
                StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }
    }

    value = default;
    return false;
}

// Безпечне виконання запитів до мікросервісів.
static async Task<JsonElement?> SafeAsync(
    string operation,
    Func<Task<JsonElement>> action,
    List<string> failures,
    ILogger logger,
    CancellationToken cancellationToken)
{
    try
    {
        return await action();
    }
    catch (OperationCanceledException)
        when (cancellationToken.IsCancellationRequested)
    {
        throw;
    }
    catch (Exception exception)
    {
        lock (failures)
        {
            failures.Add(operation);
        }

        logger.LogWarning(
            exception,
            "Aggregator dependency {Dependency} failed; returning partial response",
            operation);

        return null;
    }
}
