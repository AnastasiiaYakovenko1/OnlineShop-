using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Platform.ServiceDefaults;

public sealed class HttpMetricsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly Counter<long> _requests;
    private readonly Histogram<double> _duration;
    private readonly ObservableGauge<int> _activeGauge;
    private int _activeRequests;

    public HttpMetricsMiddleware(
        RequestDelegate next,
        IMeterFactory meterFactory,
        string meterName)
    {
        _next = next;

        var meter = meterFactory.Create(new MeterOptions(meterName));

        _requests = meter.CreateCounter<long>(
            "http.server.requests",
            unit: "{request}");

        _duration = meter.CreateHistogram<double>(
            "http.server.request.duration",
            unit: "ms");

        _activeGauge = meter.CreateObservableGauge(
            "http.server.active_requests",
            () => Volatile.Read(ref _activeRequests),
            unit: "{request}");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Interlocked.Increment(ref _activeRequests);
        var started = Stopwatch.GetTimestamp();

        try
        {
            await _next(context);
        }
        finally
        {
            Interlocked.Decrement(ref _activeRequests);

            var route = context.GetEndpoint() is RouteEndpoint endpoint
                ? endpoint.RoutePattern.RawText ?? "unknown"
                : "unmatched";

            var tags = new TagList
            {
                { "http.request.method", context.Request.Method },
                { "http.route", route },
                { "http.response.status_code", context.Response.StatusCode }
            };

            _requests.Add(1, tags);
            _duration.Record(
                Stopwatch.GetElapsedTime(started).TotalMilliseconds,
                tags);
        }
    }
}