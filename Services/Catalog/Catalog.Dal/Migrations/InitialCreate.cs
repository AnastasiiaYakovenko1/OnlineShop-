
using Catalog.Dal.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Catalog.Dal.Migrations;

[DbContext(typeof(CatalogDbContext))]
[Migration("202612010001_InitialCreate")]
public class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),

                Name = table.Column<string>(
                    type: "nvarchar(200)",
                    maxLength: 200,
                    nullable: false),

                Description = table.Column<string>(
                    type: "nvarchar(2000)",
                    maxLength: 2000,
                    nullable: false),

                Price = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false),

                Stock = table.Column<int>(
                    type: "int",
                    nullable: false),

                Category = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false),

                ImageUrl = table.Column<string>(
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
