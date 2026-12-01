
using System.Net.Http.Json;
using System.Text.Json;

namespace Platform.Aggregator.Clients;

public sealed class ReviewsClient(HttpClient http)
{
    public async Task<JsonElement> GetReviewsAsync(
        string productId,
        CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(
            $"api/reviews?productId={Uri.EscapeDataString(productId)}",
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<JsonElement>(
            cancellationToken: cancellationToken);
    }
}
