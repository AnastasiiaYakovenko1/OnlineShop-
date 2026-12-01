
var builder = DistributedApplication.CreateBuilder(args);

// Секретний пароль SQL Server.
var sqlPassword = builder.AddParameter("sql-password", secret: true);

// SQL Server із постійним сховищем.
var sql = builder.AddSqlServer("sql", password: sqlPassword)
    .WithDataVolume("onlineshop-sql-data")
    .WithLifetime(ContainerLifetime.Persistent);

// Окремі бази даних для Orders і Catalog.
var ordersDb = sql.AddDatabase("ordersdb", "OnlineShopOrders");
var catalogDb = sql.AddDatabase("catalogdb", "OnlineShopCatalog");

// MongoDB для Reviews.
var mongo = builder.AddMongoDB("mongo")
    .WithDataVolume("onlineshop-mongo-data")
    .WithLifetime(ContainerLifetime.Persistent);

var reviewsDb = mongo.AddDatabase("OnlineShopReviews");

// Мікросервіс Orders.
var orders = builder.AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(ordersDb)
    .WaitFor(ordersDb);

// Мікросервіс Catalog.
var catalog = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(catalogDb)
    .WaitFor(catalogDb);

// Мікросервіс Reviews.
var reviews = builder.AddProject<Projects.Review_WebApi>("reviews-api")
    .WithReference(reviewsDb)
    .WaitFor(reviewsDb);

// Aggregator.
var aggregator = builder.AddProject<Projects.Platform_Aggregator>("aggregator")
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
