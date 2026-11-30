using OrdersEf.Domain.Exceptions;

namespace OrdersEf.Domain.Entities;

public class Product
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = "";
    public string SKU { get; private set; } = "";
    public decimal Price { get; private set; }
    public bool IsAvailable { get; private set; } = true;
    public int AvailableStock { get; private set; }
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

    private Product() { }

    public Product(string productName, string sku, decimal price, int availableStock = 0)
    {
        if (string.IsNullOrWhiteSpace(productName)) throw new DomainException("Product name is required.");
        if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("SKU is required.");
        if (price <= 0) throw new DomainException("Price must be positive.");
        if (availableStock < 0) throw new DomainException("Stock cannot be negative.");
        ProductName = productName.Trim();
        SKU = sku.Trim().ToUpperInvariant();
        Price = price;
        AvailableStock = availableStock;
        IsAvailable = availableStock > 0;
    }

    public void ChangePrice(decimal price)
    {
        if (price <= 0) throw new DomainException("Price must be positive.");
        Price = price;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        if (AvailableStock < quantity) throw new DomainException($"Only {AvailableStock} units available.");
        AvailableStock -= quantity;
        IsAvailable = AvailableStock > 0;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        AvailableStock += quantity;
        IsAvailable = true;
    }
}
