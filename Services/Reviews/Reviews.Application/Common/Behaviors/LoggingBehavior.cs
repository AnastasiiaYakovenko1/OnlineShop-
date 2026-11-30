using MediatR;using Microsoft.Extensions.Logging;
namespace Reviews.Application.Common.Behaviors;
public sealed class LoggingBehavior<TRequest,TResponse>(ILogger<LoggingBehavior<TRequest,TResponse>> log):IPipelineBehavior<TRequest,TResponse> where TRequest:notnull
{public async Task<TResponse> Handle(TRequest request,RequestHandlerDelegate<TResponse> next,CancellationToken ct){log.LogInformation("Handling {Request}: {@Data}",typeof(TRequest).Name,request);try{var result=await next();log.LogInformation("Handled {Request}",typeof(TRequest).Name);return result;}catch(Exception ex){log.LogError(ex,"Handler failed for {Request}",typeof(TRequest).Name);throw;}}}
