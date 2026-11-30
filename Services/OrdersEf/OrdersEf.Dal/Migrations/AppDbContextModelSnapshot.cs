using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using OrdersEf.Dal.Data;

#nullable disable

namespace OrdersEf.Dal.Migrations;

[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
        modelBuilder.Entity("OrdersEf.Domain.Entities.Customer", b =>
        {
            b.Property<int>("CustomerId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("Email").IsRequired().HasMaxLength(255).HasColumnType("nvarchar(255)");
            b.Property<string>("FirstName").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("LastName").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("Phone").HasMaxLength(30).HasColumnType("nvarchar(30)");
            b.Property<DateTime>("CreatedAt").ValueGeneratedOnAdd().HasDefaultValueSql("SYSUTCDATETIME()").HasColumnType("datetime2");
            b.HasKey("CustomerId"); b.HasIndex("Email").IsUnique(); b.ToTable("Customers");
        });
        modelBuilder.Entity("OrdersEf.Domain.Entities.Product", b =>
        {
            b.Property<int>("ProductId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("AvailableStock").ValueGeneratedOnAdd().HasDefaultValue(0).HasColumnType("int");
            b.Property<bool>("IsAvailable").ValueGeneratedOnAdd().HasDefaultValue(true).HasColumnType("bit");
            b.Property<string>("ProductName").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("SKU").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
            b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            b.HasKey("ProductId"); b.HasIndex("SKU").IsUnique(); b.HasIndex("ProductName"); b.ToTable("Products", t => t.HasCheckConstraint("CK_Products_Price_Positive", "[Price] > 0"));
        });
        modelBuilder.Entity("OrdersEf.Domain.Entities.Order", b =>
        {
            b.Property<int>("OrderId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("CustomerId").HasColumnType("int");
            b.Property<DateTime>("OrderDate").ValueGeneratedOnAdd().HasDefaultValueSql("SYSUTCDATETIME()").HasColumnType("datetime2");
            b.Property<bool>("IsDeleted").ValueGeneratedOnAdd().HasDefaultValue(false).HasColumnType("bit");
            b.Property<string>("OrderNumber").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
            b.Property<string>("Status").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
            b.Property<decimal>("TotalAmount").HasColumnType("decimal(18,2)");
            b.HasKey("OrderId"); b.HasIndex("OrderNumber").IsUnique(); b.HasIndex("CustomerId");
            b.ToTable("Orders", t => t.HasCheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] >= 0"));
        });
    }
}
