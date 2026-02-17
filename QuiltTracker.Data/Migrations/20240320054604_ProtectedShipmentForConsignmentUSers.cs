using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ProtectedShipmentForConsignmentUSers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 85, false, 73, true, 1, 2 });

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 86, false, 85, true, 1, 2 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 86);
        }
    }
}
