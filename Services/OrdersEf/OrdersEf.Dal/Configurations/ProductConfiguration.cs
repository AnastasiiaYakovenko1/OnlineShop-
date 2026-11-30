using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products", t => t.HasCheckConstraint("CK_Products_Price_Positive", "[Price] > 0"));
        b.HasKey(x => x.ProductId);
        b.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
        b.Property(x => x.SKU).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.SKU).IsUnique();
        b.HasIndex(x => x.ProductName);
        b.Property(x => x.Price).HasColumnType("decimal(18,2)");
        b.Property(x => x.IsAvailable).HasDefaultValue(true);
        b.Property(x => x.AvailableStock).HasDefaultValue(0);
        b.HasMany(x => x.OrderItems).WithOne(x => x.Product).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
