
using System.Net.Http.Json;
using System.Text.Json;

namespace Platform.Aggregator.Clients;

public abstract class ServiceClient(HttpClient http)
{
    protected async Task<JsonElement> GetJsonAsync(
        string path,
        CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(
            path,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var value = await response.Content.ReadFromJsonAsync<JsonElement>(
            cancellationToken: cancellationToken);

        return value;
    }
}

public sealed class OrdersClient(HttpClient http) : ServiceClient(http)
{
    public Task<JsonElement> GetOrderAsync(
        string id,
        CancellationToken ct)
    {
        return GetJsonAsync(
            $"api/orders/{Uri.EscapeDataString(id)}",
            ct);
    }
}
