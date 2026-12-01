namespace Platform.Messaging.Contracts;

public sealed record ProductRenamedEvent : IntegrationEvent
{
    public int ProductId { get; init; }

    public string SKU { get; init; } = string.Empty;

    public string OldName { get; init; } = string.Empty;

    public string NewName { get; init; } = string.Empty;
}