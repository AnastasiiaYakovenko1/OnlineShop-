
using Orders.Api.Middleware;
using Orders.Bll.DependencyInjection;
using Orders.Dal.DependencyInjection;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Спільні налаштування платформи:
// Serilog, OpenTelemetry, Health Checks, Service Discovery.
builder.AddServiceDefaults();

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

// Correlation ID для відстеження запитів
app.UseMiddleware<CorrelationIdMiddleware>();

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

// Стандартні службові endpoints: /health та /alive
app.MapDefaultEndpoints();

app.Run();
