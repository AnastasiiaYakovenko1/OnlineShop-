using Platform.Messaging;
using Reviews.WebApi.Messaging;

using Reviews.Application;
using Reviews.Infrastructure;
using Reviews.Infrastructure.Seeding;
using Reviews.WebApi.HealthChecks;
using Reviews.WebApi.Errors;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// РЎРїС–Р»СЊРЅС– РЅР°Р»Р°С€С‚СѓРІР°РЅРЅСЏ РїР»Р°С‚С„РѕСЂРјРё:
// Serilog, OpenTelemetry, Health Checks, Service Discovery.
builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddTransient<Reviews.WebApi.Interceptors.ReviewsGrpcInterceptor>();
builder.Services.AddGrpc(options =>
    options.Interceptors.Add<Reviews.WebApi.Interceptors.ReviewsGrpcInterceptor>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Р РµС”СЃС‚СЂР°С†С–СЏ Application С‚Р° Infrastructure.
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPlatformMessaging();
builder.Services.AddHostedService<ReviewsProductEventsConsumer>();
builder.Services.AddHealthChecks()
    .AddCheck<ReviewsMongoHealthCheck>("reviews-mongodb", tags: new[] { "ready" });

builder.Services.AddGrpcHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

// Correlation ID РґР»СЏ РІС–РґСЃС‚РµР¶РµРЅРЅСЏ Р·Р°РїРёС‚С–РІ.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<HttpMetricsMiddleware>("OnlineShop.Reviews");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGrpcService<Reviews.WebApi.Grpc.ReviewsGrpcService>();
app.MapGrpcHealthChecksService();
app.MapControllers();

// РЎР»СѓР¶Р±РѕРІС– endpoints: /health С‚Р° /alive.
app.MapDefaultEndpoints();

// Р—Р°РїРѕРІРЅРµРЅРЅСЏ РїРѕС‡Р°С‚РєРѕРІРёС… РґР°РЅРёС….
using (var scope = app.Services.CreateScope())
{
    foreach (var seeder in scope.ServiceProvider.GetServices<IDataSeeder>())
    {
        await seeder.SeedAsync();
    }
}

app.Run();
