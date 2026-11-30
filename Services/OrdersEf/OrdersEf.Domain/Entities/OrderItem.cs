namespace OrdersEf.Domain.Entities;

public class OrderItem
{
    public int OrderItemId { get; private set; }
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private OrderItem() { }
    internal OrderItem(Product product, int quantity, decimal unitPrice)
    {
        Product = product;
        ProductId = product.ProductId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
