using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Discount.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Discounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<string>(type: "TEXT", nullable: false),
                    ProductName = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Percentage = table.Column<int>(type: "INTEGER", nullable: false),
                    MinimumQuantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Discounts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Discounts",
                columns: new[] { "Id", "Description", "MinimumQuantity", "Percentage", "ProductId", "ProductName" },
                values: new object[,]
                {
                    { 1, "Discount for National Unity Day", 3, 15, "05efe62c-4e7e-4e6d-92c8-3fa4b39ac67d", "Elixir 12077 Nanoweb Light-Heavy 10-52" },
                    { 2, "Valentine’s Day Discount", 5, 5, "c8634286-f0e2-42bf-8a31-d3632558866d", "Dunlop Tortex Standard 0.73 mm" },
                    { 3, "Christmas Discount.", 3, 10, "0c5e52ed-9984-4360-8d14-696fac78a1b8", "Ernie Ball 2833 Hybrid Slinky Bass 45-105" },
                    { 4, "Independence Day Discount.", 1, 10, "0a1873ad-5bce-4545-af0f-048f5be6da53", "Gibson 70s Flying V CW" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Discounts");
        }
    }
}
