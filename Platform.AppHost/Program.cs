
var builder = DistributedApplication.CreateBuilder(args);
var redis = builder.AddRedis("redis")
    .WithDataVolume("onlineshop-redis-data")
    .WithLifetime(ContainerLifetime.Persistent);

// РЎРµРєСЂРµС‚РЅРёР№ РїР°СЂРѕР»СЊ SQL Server.
var sqlPassword = builder.AddParameter("sql-password", secret: true);

// SQL Server С–Р· РїРѕСЃС‚С–Р№РЅРёРј СЃС…РѕРІРёС‰РµРј.
var sql = builder.AddSqlServer("sql", password: sqlPassword)
    .WithDataVolume("onlineshop-sql-data")
    .WithLifetime(ContainerLifetime.Persistent);

// РћРєСЂРµРјС– Р±Р°Р·Рё РґР°РЅРёС… РґР»СЏ Orders С– Catalog.
var ordersDb = sql.AddDatabase("ordersdb", "OnlineShopOrders");
var catalogDb = sql.AddDatabase("catalogdb", "OnlineShopCatalog");

// MongoDB РґР»СЏ Reviews.
var mongo = builder.AddMongoDB("mongo")
    .WithDataVolume("onlineshop-mongo-data")
    .WithLifetime(ContainerLifetime.Persistent);

var reviewsDb = mongo.AddDatabase("OnlineShopReviews");

// РњС–РєСЂРѕСЃРµСЂРІС–СЃ Orders.
var orders = builder.AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(redis)
    .WithHttpHealthCheck("/health/ready")
    .WithReference(ordersDb)
    .WaitFor(ordersDb);

// РњС–РєСЂРѕСЃРµСЂРІС–СЃ Catalog.
var catalog = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(redis)
    .WithHttpHealthCheck("/health/ready")
    .WithReference(catalogDb)
    .WaitFor(catalogDb);

// РњС–РєСЂРѕСЃРµСЂРІС–СЃ Reviews.
var reviews = builder.AddProject<Projects.Review_WebApi>("reviews-api")
    .WithHttpHealthCheck("/health/ready")
    .WithReference(reviewsDb)
    .WaitFor(reviewsDb);

// Aggregator.
var aggregator = builder.AddProject<Projects.Platform_Aggregator>("aggregator")
    .WithReference(redis)
    .WithHttpHealthCheck("/health/ready")
    .WithReference(orders)
    .WithReference(catalog)
    .WithReference(reviews)
    .WaitFor(orders)
    .WaitFor(catalog)
    .WaitFor(reviews);

// API Gateway.
var gateway = builder.AddProject<Projects.Platform_ApiGateway>("api-gateway")
    .WithReference(orders)
    .WithReference(catalog)
    .WithReference(reviews)
    .WithReference(aggregator)
    .WaitFor(orders)
    .WaitFor(catalog)
    .WaitFor(reviews)
    .WaitFor(aggregator)
    .WithHttpEndpoint(port: 5000, targetPort: 8080, name: "http");

builder.Build().Run();

