using System.Diagnostics;using MediatR;using Microsoft.Extensions.Logging;
namespace Reviews.Application.Common.Behaviors;
public sealed class PerformanceBehavior<TRequest,TResponse>(ILogger<PerformanceBehavior<TRequest,TResponse>> log):IPipelineBehavior<TRequest,TResponse> where TRequest:notnull
{public async Task<TResponse> Handle(TRequest request,RequestHandlerDelegate<TResponse> next,CancellationToken ct){var sw=Stopwatch.StartNew();var result=await next();sw.Stop();if(sw.ElapsedMilliseconds>500)log.LogWarning("Slow request {Request}: {Elapsed}ms",typeof(TRequest).Name,sw.ElapsedMilliseconds);return result;}}
