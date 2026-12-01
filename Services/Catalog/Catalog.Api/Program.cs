using Platform.Messaging;

using Catalog.Dal.Data;
using Catalog.Dal.DependencyInjection;
using Catalog.Api.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisDistributedCache("redis");
builder.Services.AddMemoryCache(options => options.SizeLimit = 1024);
builder.Services.AddScoped<Catalog.Api.Caching.CatalogCache>();

builder.Services.AddControllers();
builder.Services.AddTransient<Catalog.Api.Interceptors.CatalogGrpcInterceptor>();
builder.Services.AddGrpc(options =>
    options.Interceptors.Add<Catalog.Api.Interceptors.CatalogGrpcInterceptor>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

builder.Services.AddCatalogDal(builder.Configuration);
builder.Services.AddPlatformMessaging();
builder.Services.AddHealthChecks()
    .AddCheck<CatalogDatabaseHealthCheck>("catalog-sql", tags: new[] { "ready" })
    .AddCheck<DistributedCacheHealthCheck>("redis", failureStatus: HealthStatus.Degraded, tags: new[] { "ready" });

builder.Services.AddGrpcHealthChecks();

var app = builder.Build();

// РђРІС‚РѕРјР°С‚РёС‡РЅРµ Р·Р°СЃС‚РѕСЃСѓРІР°РЅРЅСЏ РјС–РіСЂР°С†С–Р№ Catalog.
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await db.Database.MigrateAsync();
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<HttpMetricsMiddleware>("OnlineShop.Catalog");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGrpcService<Catalog.Api.Grpc.CatalogGrpcService>();
app.MapGrpcHealthChecksService();
app.MapControllers();
app.MapDefaultEndpoints();

app.Run();
