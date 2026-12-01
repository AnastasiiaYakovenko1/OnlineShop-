var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis")
    .WithDataVolume("onlineshop-redis-data")
    .WithLifetime(ContainerLifetime.Persistent);

var sqlPassword = builder.AddParameter("sql-password", secret: true);

var sql = builder.AddSqlServer("sql", sqlPassword)
    .WithDataVolume("onlineshop-sql-data")
    .WithLifetime(ContainerLifetime.Persistent);

var ordersDb = sql.AddDatabase("ordersdb", "OnlineShopOrders");
var catalogDb = sql.AddDatabase("catalogdb", "OnlineShopCatalog");

var mongo = builder.AddMongoDB("mongo")
    .WithDataVolume("onlineshop-mongo-data")
    .WithLifetime(ContainerLifetime.Persistent);

var reviewsDb = mongo.AddDatabase("OnlineShopReviews");

var messaging = builder.AddRabbitMQ("messaging")
    .WithDataVolume("onlineshop-rabbitmq-data")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithManagementPlugin();

var orders = builder.AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(redis)
    .WithReference(ordersDb)
    .WithReference(messaging)
    .WithHttpHealthCheck("/health/ready")
    .WaitFor(ordersDb)
    .WaitFor(messaging);

var catalog = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(redis)
    .WithReference(catalogDb)
    .WithReference(messaging)
    .WithHttpHealthCheck("/health/ready")
    .WaitFor(catalogDb)
    .WaitFor(messaging);

var reviews = builder.AddProject<Projects.Review_WebApi>("reviews-api")
    .WithReference(reviewsDb)
    .WithReference(messaging)
    .WithHttpHealthCheck("/health/ready")
    .WaitFor(reviewsDb)
    .WaitFor(messaging);

var aggregator = builder.AddProject<Projects.Platform_Aggregator>("aggregator")
    .WithReference(redis)
    .WithHttpHealthCheck("/health/ready")
    .WithReference(orders)
    .WithReference(catalog)
    .WithReference(reviews)
    .WaitFor(orders)
    .WaitFor(catalog)
    .WaitFor(reviews);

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