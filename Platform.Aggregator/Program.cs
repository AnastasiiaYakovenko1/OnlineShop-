using System.Diagnostics;
using System.Text.Json;
using Catalog.Api.Protos;
using Grpc.Core;
using Microsoft.Extensions.Caching.Distributed;
using Orders.Api.Protos;
using Platform.ServiceDefaults;
using Reviews.WebApi.Protos;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Redis distributed cache
builder.AddRedisDistributedCache("redis");

// Typed gRPC clients with Aspire service discovery
builder.Services.AddGrpcClient<CatalogGrpc.CatalogGrpcClient>(options =>
{
    options.Address = new Uri("https://catalog-api");
});

builder.Services.AddGrpcClient<OrdersGrpc.OrdersGrpcClient>(options =>
{
    options.Address = new Uri("https://orders-api");
});

builder.Services.AddGrpcClient<ReviewsGrpc.ReviewsGrpcClient>(options =>
{
    options.Address = new Uri("https://reviews-api");
});

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.MapDefaultEndpoints();

app.MapGet("/api/aggregator/orders/{id:int}", async (
    int id,
    OrdersGrpc.OrdersGrpcClient ordersClient,
    CatalogGrpc.CatalogGrpcClient catalogClient,
    ReviewsGrpc.ReviewsGrpcClient reviewsClient,
    IDistributedCache cache,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var cacheKey = $"aggregator:order:v1:{id}";

    // L2 Redis cache lookup
    try
    {
        var cached = await cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cached))
        {
            logger.LogInformation("Aggregator cache hit L2: {CacheKey}", cacheKey);
            return Results.Content(cached, "application/json");
        }
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        logger.LogWarning(ex, "Redis cache read failed for {CacheKey}", cacheKey);
    }

    logger.LogInformation("Aggregator cache miss L2: {CacheKey}", cacheKey);

    using var activity = OnlineShopDiagnostics.ActivitySource.StartActivity(
        "aggregator.grpc-order",
        ActivityKind.Internal);

    activity?.SetTag("order.id", id);

    var timer = Stopwatch.StartNew();
    var failures = new List<string>();

    // Order and catalog are independent, so request them concurrently.
    var orderTask = SafeCall(
        "orders",
        async () => await ordersClient.GetOrderByIdAsync(
            new OrderRequest { OrderId = id },
            cancellationToken: cancellationToken).ResponseAsync,
        failures,
        logger,
        cancellationToken);

    var catalogTask = SafeCall(
        "catalog",
        async () => await catalogClient.GetProductsAsync(
            new EmptyRequest(),
            cancellationToken: cancellationToken).ResponseAsync,
        failures,
        logger,
        cancellationToken);

    await Task.WhenAll(orderTask, catalogTask);

    var order = await orderTask;
    var catalog = await catalogTask;

    var products = catalog?.Products.ToList() ?? [];

    // Fetch reviews for catalog products concurrently.
    var reviewTasks = products.Select(product =>
        SafeCall(
            $"reviews:{product.Id}",
            async () => await reviewsClient.GetReviewsByProductAsync(
                new ReviewsRequest
                {
                    ProductId = product.Id.ToString(),
                    Page = 1,
                    PageSize = 10
                },
                cancellationToken: cancellationToken).ResponseAsync,
            failures,
            logger,
            cancellationToken))
        .ToArray();

    await Task.WhenAll(reviewTasks);

    var reviews = reviewTasks
        .SelectMany(task => task.Result?.Reviews ?? [])
        .ToList();

    timer.Stop();

    logger.LogInformation(
        "Aggregator completed in {DurationMs} ms. Failures: {FailureCount}",
        timer.Elapsed.TotalMilliseconds,
        failures.Count);

    var response = new
    {
        Order = order,
        Products = products,
        Reviews = reviews,
        Failures = failures,
        IsPartial = failures.Count > 0
    };

    var json = JsonSerializer.Serialize(response);

    // Cache only complete responses, never partial results.
    if (failures.Count == 0 && order is not null)
    {
        try
        {
            await cache.SetStringAsync(
                cacheKey,
                json,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(45)
                },
                cancellationToken);

            logger.LogInformation("Aggregator response cached in Redis: {CacheKey}", cacheKey);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Redis cache write failed for {CacheKey}", cacheKey);
        }
    }

    return Results.Content(json, "application/json");
});

app.Run();

static async Task<T?> SafeCall<T>(
    string operation,
    Func<Task<T>> action,
    List<string> failures,
    ILogger logger,
    CancellationToken cancellationToken)
    where T : class
{
    try
    {
        return await action();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
        throw;
    }
    catch (RpcException ex)
    {
        lock (failures)
        {
            failures.Add(operation);
        }

        logger.LogWarning(
            ex,
            "gRPC operation {Operation} failed with status {Status}",
            operation,
            ex.StatusCode);

        return null;
    }
    catch (Exception ex)
    {
        lock (failures)
        {
            failures.Add(operation);
        }

        logger.LogWarning(ex, "Operation {Operation} failed", operation);
        return null;
    }
}
