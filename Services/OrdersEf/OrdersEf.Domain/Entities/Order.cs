using OrdersEf.Domain.Exceptions;

namespace OrdersEf.Domain.Entities;

public class Order
{
    public int OrderId { get; private set; }
    public string OrderNumber { get; private set; } = "";
    public int CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
    public string Status { get; private set; } = "New";
    public decimal TotalAmount { get; private set; }
    public bool IsDeleted { get; private set; }
    public OrderDetails? Details { get; private set; }
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; private set; } = new List<OrderStatusHistory>();
    public PaymentRecord? Payment { get; private set; }

    private Order() { }

    public Order(string orderNumber, int customerId)
    {
        if (string.IsNullOrWhiteSpace(orderNumber)) throw new DomainException("Order number is required.");
        if (customerId <= 0) throw new DomainException("Customer ID must be positive.");
        OrderNumber = orderNumber.Trim();
        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
    }

    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        product.RemoveStock(quantity);
        Items.Add(new OrderItem(product, quantity, product.Price));
        TotalAmount += product.Price * quantity;
    }

    public void SetDetails(string recipientName, string address, string city, string deliveryMethod)
    {
        Details = new OrderDetails(recipientName, address, city, deliveryMethod);
    }

    public void ChangeStatus(string newStatus)
    {
        var allowed = new[] { "New", "Processing", "Shipped", "Delivered", "Cancelled" };
        if (!allowed.Contains(newStatus)) throw new DomainException("Invalid order status.");
        if (Status == "Delivered" || Status == "Cancelled") throw new DomainException("A completed order cannot change status.");
        StatusHistory.Add(new OrderStatusHistory(Status, newStatus));
        Status = newStatus;
    }
}
