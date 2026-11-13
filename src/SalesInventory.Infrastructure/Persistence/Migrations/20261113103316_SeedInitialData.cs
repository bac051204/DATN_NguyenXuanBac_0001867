using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesInventory.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Hand-written demo data (InsertData, not HasData) so the SQLite test database
    /// created via EnsureCreated stays empty. Reuses the 3 categories (Id 1-3) seeded
    /// by InitialCreate. Explicit Ids; the tables were empty when this was written.
    /// </summary>
    /// <remarks>
    /// TODO: seeded StockQuantity has no matching StockMovement row yet. When the
    /// StockMovements table is added, its migration must generate an opening-balance
    /// ("Tồn đầu kỳ") row per product (docs/database-design.md section 4.3).
    /// </remarks>
    public partial class SeedInitialData : Migration
    {
        private static readonly int[] ProductIds = { 1, 2, 3, 4, 5 };
        private static readonly int[] SupplierIds = { 1, 2 };
        private static readonly int[] CustomerIds = { 1, 2 };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Sku", "Name", "PurchasePrice", "SalePrice", "StockQuantity", "CategoryId" },
                values: new object[,]
                {
                    { 1, "DEMO-001", "Bút bi Thiên Long TL-027", 3500m, 5000m, 100, 1 },
                    { 2, "DEMO-002", "Vở kẻ ngang 200 trang", 12000m, 16000m, 50, 1 },
                    { 3, "DEMO-003", "Chảo chống dính 26cm", 150000m, 210000m, 20, 2 },
                    { 4, "DEMO-004", "Nước mắm Nam Ngư 500ml", 28000m, 35000m, 40, 3 },
                    { 5, "DEMO-005", "Gạo ST25 túi 5kg", 150000m, 185000m, 30, 3 },
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Name", "Phone", "Email", "Address" },
                values: new object[,]
                {
                    { 1, "Công ty TNHH Văn phòng phẩm Minh An", "0281234567", "lienhe@minhan.example", "12 Nguyễn Trãi, Quận 1, TP. Hồ Chí Minh" },
                    { 2, "Công ty CP Thực phẩm Phương Nam", "0287654321", null, "45 Lê Lợi, Quận 3, TP. Hồ Chí Minh" },
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "FullName", "Phone", "Email", "Address" },
                values: new object[,]
                {
                    { 1, "Nguyễn Văn An", "0901234567", "an.nguyen@example.com", "78 Hai Bà Trưng, Quận 1, TP. Hồ Chí Minh" },
                    { 2, "Trần Thị Bình", "0912345678", null, null },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete only the rows inserted by Up(), by their explicit Ids.
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "Id", keyValues: CustomerIds.Cast<object>().ToArray());
            migrationBuilder.DeleteData(table: "Suppliers", keyColumn: "Id", keyValues: SupplierIds.Cast<object>().ToArray());
            migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValues: ProductIds.Cast<object>().ToArray());
        }
    }
}
