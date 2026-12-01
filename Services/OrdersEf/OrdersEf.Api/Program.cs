
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersEf.Bll;
using OrdersEf.Bll.DTOs;
using OrdersEf.Bll.Validation;
using OrdersEf.Dal;
using OrdersEf.Dal.Data;
using OrdersEf.Dal.Seeding;
using OrdersEf.Api.Middleware;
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

builder.Services.AddOrdersEfDal(builder.Configuration);
builder.Services.AddOrdersEfBll();

var app = builder.Build();

app.UseExceptionHandler();

// Correlation ID для відстеження запитів між сервісами.
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.UseAuthorization();

app.MapControllers();

// Службові endpoints: /health та /alive.
app.MapDefaultEndpoints();

// Code-First: застосування міграцій та ідемпотентний seed поза Production.
if (!app.Environment.IsProduction())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db);
}

app.Run();
