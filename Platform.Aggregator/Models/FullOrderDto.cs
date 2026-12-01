using System.Text.Json;
using System.Text.Json.Serialization;

namespace Platform.Aggregator.Models;

public sealed record FullOrderDto(
    [property: JsonPropertyName("order")] JsonElement? Order,
    [property: JsonPropertyName("products")] IReadOnlyList<JsonElement> Products,
    [property: JsonPropertyName("reviews")] IReadOnlyList<JsonElement> Reviews,
    [property: JsonPropertyName("partialFailures")] IReadOnlyList<string> PartialFailures);
