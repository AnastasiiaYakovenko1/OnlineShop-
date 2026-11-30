using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("OrderItems", t => t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0"));
        b.HasKey(x => x.OrderItemId);
        b.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        b.HasIndex(x => new { x.OrderId, x.ProductId });
    }
}
