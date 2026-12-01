
using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Platform.ServiceDefaults;

namespace Microsoft.Extensions.Hosting;

public static class Extensions
{
    public static IHostApplicationBuilder AddServiceDefaults(
        this IHostApplicationBuilder builder)
    {
        var serviceName =
            builder.Configuration["OTEL_SERVICE_NAME"]
            ?? builder.Environment.ApplicationName;

        // Health Checks
        builder.Services.AddProblemDetails();
        builder.Services.AddHealthChecks();

        // Service Discovery
        builder.Services.AddServiceDiscovery();

        // Correlation ID
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddTransient<CorrelationIdDelegatingHandler>();

        // HTTP Resilience and Correlation ID propagation
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
            http.AddHttpMessageHandler<CorrelationIdDelegatingHandler>();
        });

        // Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(
                builder.Environment.IsDevelopment()
                    ? LogEventLevel.Debug
                    : LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("ServiceName", serviceName)
            .Enrich.WithProperty(
                "Environment",
                builder.Environment.EnvironmentName)
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .WriteTo.Console(new CompactJsonFormatter())
            .CreateLogger();

        builder.Logging.ClearProviders();

        builder.Services.AddSerilog(
            Log.Logger,
            dispose: true,
            writeToProviders: true);

        // OpenTelemetry
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource =>
                resource.AddService(serviceName))
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter("OnlineShop.Cache");
            })
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                    })
                    .AddHttpClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                    })
                    .AddSqlClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                    })
                    .AddSource("OnlineShop.Business")
                    .AddSource(
                        "MongoDB.Driver.Core.Extensions.DiagnosticSources");
            })
            .UseOtlpExporter();

        return builder;
    }

    public static WebApplication MapDefaultEndpoints(
        this WebApplication app)
    {
        app.MapHealthChecks("/health").AllowAnonymous();

        app.MapHealthChecks(
            "/alive",
            new HealthCheckOptions
            {
                Predicate = _ => false
            }).AllowAnonymous();

        return app;
    }
}

// Custom ActivitySource for business operations
public static class OnlineShopDiagnostics
{
    public static readonly ActivitySource ActivitySource =
        new("OnlineShop.Business", "1.0.0");
}
