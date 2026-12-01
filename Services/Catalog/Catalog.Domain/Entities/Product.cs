
namespace Catalog.Domain.Entities;

public class Product
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public string Category { get; private set; } = string.Empty;

    public string? ImageUrl { get; private set; }

    private Product() { }

    public Product(
        string name,
        string description,
        decimal price,
        int stock,
        string category,
        string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category is required.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Stock = stock;
        Category = category.Trim();
        ImageUrl = imageUrl;
    }

    public void Update(
        string name,
        string description,
        decimal price,
        int stock,
        string category,
        string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category is required.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Stock = stock;
        Category = category.Trim();
        ImageUrl = imageUrl;
    }
}
