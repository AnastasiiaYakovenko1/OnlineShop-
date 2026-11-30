using Orders.Api.Middleware;
using Orders.Bll.DependencyInjection;
using Orders.Dal.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Реєстрація контролерів
builder.Services.AddControllers();

// Реєстрація Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Реєстрація DAL та BLL
builder.Services.AddOrdersDal();
builder.Services.AddOrdersBll();

// Реєстрація обробки помилок
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Обробка помилок
app.UseExceptionHandler();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Маршрутизація
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
