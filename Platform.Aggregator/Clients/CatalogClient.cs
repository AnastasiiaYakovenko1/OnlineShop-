
using System.Net.Http.Json;
using System.Text.Json;

namespace Platform.Aggregator.Clients;

public sealed class CatalogClient(HttpClient http)
{
    public async Task<JsonElement> GetProductAsync(
        string id,
        CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(
            $"api/products/{Uri.EscapeDataString(id)}",
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<JsonElement>(
            cancellationToken: cancellationToken);
    }
}
