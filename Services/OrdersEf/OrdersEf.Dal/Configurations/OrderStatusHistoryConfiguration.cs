using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> b)
    {
        b.ToTable("OrderStatusHistory");
        b.HasKey(x => x.HistoryId);
        b.Property(x => x.OldStatus).HasMaxLength(30).IsRequired();
        b.Property(x => x.NewStatus).HasMaxLength(30).IsRequired();
        b.Property(x => x.ChangedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
