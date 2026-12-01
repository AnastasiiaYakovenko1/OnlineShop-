namespace Platform.Messaging.Contracts;

public sealed record ProductPriceChangedEvent : IntegrationEvent
{
    public int ProductId { get; init; }

    public string SKU { get; init; } = string.Empty;

    public string ProductName { get; init; } = string.Empty;

    public decimal OldPrice { get; init; }

    public decimal NewPrice { get; init; }

    public bool IsAvailable { get; init; }
}