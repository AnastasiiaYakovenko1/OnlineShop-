namespace OrdersEf.Domain.Entities;

public class OrderStatusHistory
{
    public int HistoryId { get; private set; }
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public string OldStatus { get; private set; } = "";
    public string NewStatus { get; private set; } = "";
    public DateTime ChangedAt { get; private set; } = DateTime.UtcNow;

    private OrderStatusHistory() { }
    internal OrderStatusHistory(string oldStatus, string newStatus)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangedAt = DateTime.UtcNow;
    }
}
