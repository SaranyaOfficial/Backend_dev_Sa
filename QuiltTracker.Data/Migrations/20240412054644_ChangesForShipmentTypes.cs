using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangesForShipmentTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 34,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 38,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 44,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 47,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 60,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 63,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 72,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 76,
                column: "IsActive",
                value: false);

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 87, false, 31, true, 2, 4 },
                    { 88, false, 43, true, 2, 4 },
                    { 89, false, 55, true, 2, 4 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 34,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 38,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 44,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 47,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 60,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 63,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 72,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 76,
                column: "IsActive",
                value: true);
        }
    }
}
