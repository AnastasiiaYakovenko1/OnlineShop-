var builder = DistributedApplication.CreateBuilder(args);

// SQL Server та MongoDB зберігання залишаються такими, як у ЛР №05.
var sqlPassword = builder.AddParameter("sql-password", secret: true);
var sql = builder.AddSqlServer("sql", password: sqlPassword)
    .WithDataVolume("onlineshop-sql-data")
    .WithLifetime(ContainerLifetime.Persistent);
var ordersDb = sql.AddDatabase("ordersdb", "OnlineShopOrders");
var catalogDb = sql.AddDatabase("catalogdb", "OnlineShopCatalog");

var mongo = builder.AddMongoDB("mongo")
    .WithDataVolume("onlineshop-mongo-data")
    .WithLifetime(ContainerLifetime.Persistent);
var reviewsDb = mongo.AddDatabase("OnlineShopReviews");

// Redis — спільна інфраструктура кешування.
var redis = builder.AddRedis("redis")
    .WithDataVolume("onlineshop-redis-data")
    .WithLifetime(ContainerLifetime.Persistent);

var orders = builder.AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(ordersDb).WaitFor(ordersDb)
    .WithReference(redis).WaitFor(redis);

var catalog = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(catalogDb).WaitFor(catalogDb)
    .WithReference(redis).WaitFor(redis);

var reviews = builder.AddProject<Projects.Reviews_WebApi>("reviews-api")
    .WithReference(reviewsDb).WaitFor(reviewsDb)
    .WithReference(redis).WaitFor(redis);

var aggregator = builder.AddProject<Projects.Platform_Aggregator>("aggregator")
    .WithReference(orders).WithReference(catalog).WithReference(reviews)
    .WithReference(redis)
    .WaitFor(orders).WaitFor(catalog).WaitFor(reviews).WaitFor(redis);

var gateway = builder.AddProject<Projects.Platform_ApiGateway>("api-gateway")
    .WithReference(orders).WithReference(catalog).WithReference(reviews).WithReference(aggregator)
    .WaitFor(aggregator)
    .WithHttpEndpoint(port: 5000, targetPort: 8080, name: "http");

builder.Build().Run();
