using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RegionAddInUserPropnew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "InventoryStatusConfigurationId", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 109, 3, 2 });

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "InventoryStatusConfigurationId", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 109, 3, 3 });

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 37,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 1, 2 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "InventoryStatusConfigurationId", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 97, 1, 3 });

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "InventoryStatusConfigurationId", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 97, 1, 4 });

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 37,
                column: "ToLocationTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[] { 3, 3 });

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 39, false, 109, true, 3, 4 },
                    { 40, false, 109, true, 1, 2 },
                    { 41, false, 109, true, 1, 3 },
                    { 42, false, 109, true, 1, 4 }
                });
        }
    }
}
