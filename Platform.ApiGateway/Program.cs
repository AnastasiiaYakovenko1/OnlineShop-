
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Спільні налаштування: логування, OpenTelemetry,
// Service Discovery та обробка HTTP-запитів.
builder.AddServiceDefaults();

// Налаштування YARP Reverse Proxy.
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

// Додаємо Correlation ID до кожного запиту.
app.UseMiddleware<CorrelationIdMiddleware>();

// Логування маршрутизації та часу обробки запиту.
app.Use(async (context, next) =>
{
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    try
    {
        await next();
    }
    finally
    {
        stopwatch.Stop();

        var logger = context.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("Gateway.Routing");

        var correlationId = context.Request.Headers["X-Correlation-Id"].ToString();

        logger.LogInformation(
            "Gateway routed {Path}; status {StatusCode}; duration {DurationMs} ms; correlationId {CorrelationId}",
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.Elapsed.TotalMilliseconds,
            correlationId);
    }
});

// Перевірка працездатності сервісу.
app.MapDefaultEndpoints();

// Перенаправлення запитів до мікросервісів.
app.MapReverseProxy();

app.Run();
