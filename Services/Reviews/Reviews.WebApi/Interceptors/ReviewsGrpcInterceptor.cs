using System.Diagnostics;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace Reviews.WebApi.Interceptors;

public sealed class ReviewsGrpcInterceptor(ILogger<ReviewsGrpcInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        var stopwatch = Stopwatch.StartNew();
        var statusCode = StatusCode.OK;

        try
        {
            return await continuation(request, context);
        }
        catch (RpcException ex)
        {
            statusCode = ex.StatusCode;
            throw;
        }
        catch (OperationCanceledException)
        {
            statusCode = StatusCode.Cancelled;
            throw;
        }
        catch (Exception ex)
        {
            statusCode = StatusCode.Unknown;
            logger.LogError(ex,
                "gRPC call failed: {Method}, peer: {Peer}",
                context.Method, context.Peer);
            throw;
        }
        finally
        {
            stopwatch.Stop();

            logger.LogInformation(
                "gRPC call: {Method}; Peer: {Peer}; Status: {Status}; DurationMs: {DurationMs}",
                context.Method,
                context.Peer,
                statusCode,
                stopwatch.Elapsed.TotalMilliseconds);
        }
    }
}
