using Microsoft.EntityFrameworkCore;
using OrdersEf.Dal.Data;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Seeding;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (!await db.Customers.AnyAsync(ct))
            db.Customers.Add(new Customer("Test", "Customer", "test.customer@example.com", "+380000000000"));

        if (!await db.Products.AnyAsync(ct))
        {
            var laptop = new Product("Laptop X15", "LAP-X15", 25999.00m, 10);
            var mouse = new Product("Wireless Mouse", "MOU-001", 799.00m, 30);
            db.Products.AddRange(laptop, mouse);
        }
        await db.SaveChangesAsync(ct);
    }
}
