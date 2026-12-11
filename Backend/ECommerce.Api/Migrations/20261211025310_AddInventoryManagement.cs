using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Inventories",
                newName: "LastUpdated");

            migrationBuilder.AddColumn<int>(
                name: "AvailableStock",
                table: "Inventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReorderLevel",
                table: "Inventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(
                "UPDATE Inventories SET AvailableStock = CASE WHEN StockQuantity < 0 THEN 0 ELSE StockQuantity END;");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Inventories");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Inventories_AvailableStock_NonNegative",
                table: "Inventories",
                sql: "[AvailableStock] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Inventories_ReorderLevel_NonNegative",
                table: "Inventories",
                sql: "[ReorderLevel] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Inventories_AvailableStock_NonNegative",
                table: "Inventories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Inventories_ReorderLevel_NonNegative",
                table: "Inventories");

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Inventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(
                "UPDATE Inventories SET StockQuantity = AvailableStock;");

            migrationBuilder.DropColumn(
                name: "AvailableStock",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "ReorderLevel",
                table: "Inventories");

            migrationBuilder.RenameColumn(
                name: "LastUpdated",
                table: "Inventories",
                newName: "UpdatedAt");
        }
    }
}
