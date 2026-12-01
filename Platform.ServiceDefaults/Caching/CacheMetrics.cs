using System.Diagnostics.Metrics;

namespace Platform.ServiceDefaults;

public static class CacheMetrics
{
    private static readonly Meter Meter = new("OnlineShop.Cache", "1.0.0");

    private static readonly Counter<long> Hits =
        Meter.CreateCounter<long>("cache.hits");

    private static readonly Counter<long> Misses =
        Meter.CreateCounter<long>("cache.misses");

    public static void Hit(string level, string service) =>
        Hits.Add(1,
            new KeyValuePair<string, object?>("cache.level", level),
            new KeyValuePair<string, object?>("service", service));

    public static void Miss(string level, string service) =>
        Misses.Add(1,
            new KeyValuePair<string, object?>("cache.level", level),
            new KeyValuePair<string, object?>("service", service));
}
