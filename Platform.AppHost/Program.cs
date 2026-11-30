
var builder = DistributedApplication.CreateBuilder(args);

// Підключення до вже створеної бази даних
var ordersDatabase = builder.AddConnectionString("OrdersDatabase");

// Додавання API та передавання йому рядка підключення
builder.AddProject<Projects.Orders_Api>("orders-api")
       .WithReference(ordersDatabase);

// Запуск Aspire
builder.Build().Run();
