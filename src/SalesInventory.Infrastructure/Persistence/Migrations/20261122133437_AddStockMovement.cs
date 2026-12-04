using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesInventory.Infrastructure.Persistence.Migrations
{
    /// <summary>Bài 27: StockMovements ledger + Products.AverageCost, with opening-balance rows for existing stock.</summary>
    public partial class AddStockMovement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AverageCost",
                table: "Products",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "StockMovements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    QuantityAfter = table.Column<int>(type: "int", nullable: false),
                    ReferenceType = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMovements", x => x.Id);
                    table.CheckConstraint("CK_StockMovements_MovementType", "[MovementType] IN ('Import','Sale','Adjustment')");
                    table.CheckConstraint("CK_StockMovements_Quantity_NonZero", "[Quantity] <> 0");
                    table.CheckConstraint("CK_StockMovements_QuantityAfter_NonNegative", "[QuantityAfter] >= 0");
                    table.CheckConstraint("CK_StockMovements_QuantitySign", "([MovementType] = 'Import' AND [Quantity] > 0) OR ([MovementType] = 'Sale' AND [Quantity] < 0) OR [MovementType] = 'Adjustment'");
                    table.CheckConstraint("CK_StockMovements_ReferenceType", "[ReferenceType] IN ('PurchaseOrder','SalesOrder','StockCount')");
                    table.ForeignKey(
                        name: "FK_StockMovements_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovements_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_CreatedAtUtc",
                table: "StockMovements",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_CreatedByUserId",
                table: "StockMovements",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_ProductId_Id",
                table: "StockMovements",
                columns: new[] { "ProductId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_ReferenceType_ReferenceId",
                table: "StockMovements",
                columns: new[] { "ReferenceType", "ReferenceId" });

            // Existing stock: start the weighted average cost at the reference purchase price.
            migrationBuilder.Sql("UPDATE Products SET AverageCost = PurchasePrice;");

            // Opening balance ("tồn đầu kỳ", database-design.md 4.3): one Adjustment per product with stock,
            // so SUM(StockMovements.Quantity) = Products.StockQuantity holds from the start.
            migrationBuilder.Sql(@"
INSERT INTO StockMovements (ProductId, MovementType, Quantity, QuantityAfter, ReferenceType, ReferenceId, Reason, UnitCost, CreatedByUserId, CreatedAtUtc)
SELECT Id, 'Adjustment', StockQuantity, StockQuantity, 'StockCount', NULL, 'OpeningBalance', PurchasePrice, NULL, SYSUTCDATETIME()
FROM Products
WHERE StockQuantity > 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockMovements");

            migrationBuilder.DropColumn(
                name: "AverageCost",
                table: "Products");
        }
    }
}
