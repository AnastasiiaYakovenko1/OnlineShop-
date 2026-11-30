namespace OrdersEf.Domain.Entities;

public class PaymentRecord
{
    public int PaymentId { get; private set; }
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public string PaymentMethod { get; private set; } = "";
    public string PaymentStatus { get; private set; } = "Pending";
    public string? TransactionCode { get; private set; }
    public DateTime? PaidAt { get; private set; }

    private PaymentRecord() { }
    public PaymentRecord(int orderId, decimal amount, string paymentMethod)
    {
        if (orderId <= 0) throw new ArgumentException("Order ID must be positive.");
        if (amount <= 0) throw new ArgumentException("Payment amount must be positive.");
        if (string.IsNullOrWhiteSpace(paymentMethod)) throw new ArgumentException("Payment method is required.");
        OrderId = orderId;
        Amount = amount;
        PaymentMethod = paymentMethod.Trim();
    }
}
