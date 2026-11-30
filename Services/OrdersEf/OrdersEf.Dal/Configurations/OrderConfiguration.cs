using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders", t => t.HasCheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] >= 0"));
        b.HasKey(x => x.OrderId);
        b.Property(x => x.OrderNumber).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.OrderNumber).IsUnique();
        b.Property(x => x.Status).HasMaxLength(30).IsRequired();
        b.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
        b.Property(x => x.OrderDate).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.IsDeleted).HasDefaultValue(false);
        b.HasOne(x => x.Customer).WithMany(x => x.Orders).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Details).WithOne(x => x.Order).HasForeignKey<OrderDetails>(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.StatusHistory).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Payment).WithOne(x => x.Order).HasForeignKey<PaymentRecord>(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
