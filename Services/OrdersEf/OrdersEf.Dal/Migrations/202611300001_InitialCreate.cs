using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OrdersEf.Dal.Data;

#nullable disable

namespace OrdersEf.Dal.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("202611300001_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CustomerId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
            },
            constraints: table => table.PrimaryKey("PK_Customers", x => x.CustomerId));

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                AvailableStock = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductId);
                table.CheckConstraint("CK_Products_Price_Positive", "[Price] > 0");
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderId);
                table.CheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] >= 0");
                table.ForeignKey("FK_Orders_Customers_CustomerId", x => x.CustomerId, "Customers", "CustomerId", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderDetails",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false),
                RecipientName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                DeliveryAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DeliveryMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                CustomerComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderDetails", x => x.OrderId);
                table.ForeignKey("FK_OrderDetails_Orders_OrderId", x => x.OrderId, "Orders", "OrderId", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                OrderItemId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                table.CheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                table.ForeignKey("FK_OrderItems_Orders_OrderId", x => x.OrderId, "Orders", "OrderId", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_OrderItems_Products_ProductId", x => x.ProductId, "Products", "ProductId", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderStatusHistory",
            columns: table => new
            {
                HistoryId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                OldStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                NewStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderStatusHistory", x => x.HistoryId);
                table.ForeignKey("FK_OrderStatusHistory_Orders_OrderId", x => x.OrderId, "Orders", "OrderId", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PaymentRecords",
            columns: table => new
            {
                PaymentId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PaymentStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                TransactionCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaymentRecords", x => x.PaymentId);
                table.CheckConstraint("CK_PaymentRecords_Amount", "[Amount] > 0");
                table.ForeignKey("FK_PaymentRecords_Orders_OrderId", x => x.OrderId, "Orders", "OrderId", onDelete: ReferentialAction.Cascade);
            });
        migrationBuilder.CreateIndex("IX_Customers_Email", "Customers", "Email", unique: true);
        migrationBuilder.CreateIndex("IX_Products_SKU", "Products", "SKU", unique: true);
        migrationBuilder.CreateIndex("IX_Products_ProductName", "Products", "ProductName");
        migrationBuilder.CreateIndex("IX_Orders_OrderNumber", "Orders", "OrderNumber", unique: true);
        migrationBuilder.CreateIndex("IX_Orders_CustomerId", "Orders", "CustomerId");
        migrationBuilder.CreateIndex("IX_OrderItems_OrderId_ProductId", "OrderItems", new[] { "OrderId", "ProductId" });
        migrationBuilder.CreateIndex("IX_OrderItems_ProductId", "OrderItems", "ProductId");
        migrationBuilder.CreateIndex("IX_OrderStatusHistory_OrderId", "OrderStatusHistory", "OrderId");
        migrationBuilder.CreateIndex("IX_PaymentRecords_OrderId", "PaymentRecords", "OrderId", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("OrderDetails");
        migrationBuilder.DropTable("OrderStatusHistory");
        migrationBuilder.DropTable("PaymentRecords");
        migrationBuilder.DropTable("OrderItems");
        migrationBuilder.DropTable("Orders");
        migrationBuilder.DropTable("Products");
        migrationBuilder.DropTable("Customers");
    }
}
