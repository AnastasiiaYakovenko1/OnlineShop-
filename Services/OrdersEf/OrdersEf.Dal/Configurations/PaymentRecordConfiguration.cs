using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Configurations;
public class PaymentRecordConfiguration : IEntityTypeConfiguration<PaymentRecord>
{
    public void Configure(EntityTypeBuilder<PaymentRecord> b)
    {
        b.ToTable("PaymentRecords", t => t.HasCheckConstraint("CK_PaymentRecords_Amount", "[Amount] > 0"));
        b.HasKey(x => x.PaymentId);
        b.HasIndex(x => x.OrderId).IsUnique();
        b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        b.Property(x => x.PaymentMethod).HasMaxLength(100).IsRequired();
        b.Property(x => x.PaymentStatus).HasMaxLength(30).IsRequired();
        b.Property(x => x.TransactionCode).HasMaxLength(255);
    }
}
