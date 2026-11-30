using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrdersEf.Domain.Exceptions;

namespace OrdersEf.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var status = exception switch
        {
            EntityNotFoundException => StatusCodes.Status404NotFound,
            ValidationException => StatusCodes.Status400BadRequest,
            ConflictException => StatusCodes.Status409Conflict,
            DomainException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        _logger.LogError(exception, "Request {RequestPath} failed with {StatusCode}", context.Request.Path, status);
        var problem = new ProblemDetails
        {
            Status = status,
            Title = status switch
            {
                400 => "Validation failed",
                404 => "Resource not found",
                409 => "Conflict",
                _ => "Internal server error"
            },
            Detail = status == 500 && !_environment.IsDevelopment()
                ? "An unexpected error occurred."
                : exception.Message,
            Instance = context.Request.Path
        };
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
