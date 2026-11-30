using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class OrderDetailsConfiguration : IEntityTypeConfiguration<OrderDetails>
{
    public void Configure(EntityTypeBuilder<OrderDetails> b)
    {
        b.ToTable("OrderDetails");
        b.HasKey(x => x.OrderId);
        b.Property(x => x.RecipientName).HasMaxLength(150).IsRequired();
        b.Property(x => x.DeliveryAddress).HasMaxLength(300).IsRequired();
        b.Property(x => x.City).HasMaxLength(100).IsRequired();
        b.Property(x => x.DeliveryMethod).HasMaxLength(50).IsRequired();
        b.Property(x => x.PostalCode).HasMaxLength(20);
        b.Property(x => x.CustomerComment).HasMaxLength(1000);
    }
}
