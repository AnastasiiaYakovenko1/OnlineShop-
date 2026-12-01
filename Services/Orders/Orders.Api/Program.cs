using Platform.Messaging;
using Orders.Api.Messaging;

using Orders.Api.Middleware;
using Orders.Bll.DependencyInjection;
using Orders.Dal.DependencyInjection;
using Orders.Api.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Platform.ServiceDefaults;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// РЎРїС–Р»СЊРЅС– РЅР°Р»Р°С€С‚СѓРІР°РЅРЅСЏ РїР»Р°С‚С„РѕСЂРјРё:
// Serilog, OpenTelemetry, Health Checks, Service Discovery.
builder.AddServiceDefaults();
builder.AddRedisDistributedCache("redis");
builder.Services.AddMemoryCache(options => options.SizeLimit = 1024);
builder.Services.AddScoped<Orders.Api.Caching.OrdersCache>();

// Р РµС”СЃС‚СЂР°С†С–СЏ РєРѕРЅС‚СЂРѕР»РµСЂС–РІ
builder.Services.AddControllers();
builder.Services.AddTransient<Orders.Api.Interceptors.OrdersGrpcInterceptor>();
builder.Services.AddGrpc(options =>
    options.Interceptors.Add<Orders.Api.Interceptors.OrdersGrpcInterceptor>());

// Р РµС”СЃС‚СЂР°С†С–СЏ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Р РµС”СЃС‚СЂР°С†С–СЏ DAL С‚Р° BLL
builder.Services.AddOrdersDal();
builder.Services.AddPlatformMessaging();
builder.Services.AddHostedService<OrdersProductEventsConsumer>();
builder.Services.AddHealthChecks()
    .AddCheck<OrdersDatabaseHealthCheck>("orders-sql", tags: new[] { "ready" })
    .AddCheck<DistributedCacheHealthCheck>("redis", failureStatus: HealthStatus.Degraded, tags: new[] { "ready" });
builder.Services.AddOrdersBll();

// Р РµС”СЃС‚СЂР°С†С–СЏ РѕР±СЂРѕР±РєРё РїРѕРјРёР»РѕРє
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddGrpcHealthChecks();

var app = builder.Build();

// РћР±СЂРѕР±РєР° РїРѕРјРёР»РѕРє
app.UseExceptionHandler();

// Correlation ID РґР»СЏ РІС–РґСЃС‚РµР¶РµРЅРЅСЏ Р·Р°РїРёС‚С–РІ
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<HttpMetricsMiddleware>("OnlineShop.Orders");

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// РњР°СЂС€СЂСѓС‚РёР·Р°С†С–СЏ
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGrpcService<Orders.Api.Grpc.OrdersGrpcService>();
app.MapGrpcHealthChecksService();
app.MapControllers();

// РЎС‚Р°РЅРґР°СЂС‚РЅС– СЃР»СѓР¶Р±РѕРІС– endpoints: /health С‚Р° /alive
app.MapDefaultEndpoints();

app.Run();
