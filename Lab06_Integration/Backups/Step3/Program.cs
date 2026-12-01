
using Reviews.Application;
using Reviews.Infrastructure;
using Reviews.Infrastructure.Seeding;
using Reviews.WebApi.Errors;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Спільні налаштування платформи:
// Serilog, OpenTelemetry, Health Checks, Service Discovery.
builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Реєстрація Application та Infrastructure.
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

// Correlation ID для відстеження запитів.
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// Службові endpoints: /health та /alive.
app.MapDefaultEndpoints();

// Заповнення початкових даних.
using (var scope = app.Services.CreateScope())
{
    foreach (var seeder in scope.ServiceProvider.GetServices<IDataSeeder>())
    {
        await seeder.SeedAsync();
    }
}

app.Run();
