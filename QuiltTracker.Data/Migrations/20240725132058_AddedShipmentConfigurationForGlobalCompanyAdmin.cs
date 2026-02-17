using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedShipmentConfigurationForGlobalCompanyAdmin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RoleConfiguration",
                columns: new[] { "Id", "AllowMockPalletShipment", "AssignAndShipAllowed", "IsActive", "RoleId", "ShipmentLocationTypeId", "ValidateUserMapping" },
                values: new object[] { 11, false, true, true, 11, null, false });

            migrationBuilder.InsertData(
                table: "InventoryStatusConfiguration",
                columns: new[] { "Id", "IsActive", "IsAssignedInventoryFilter", "IsForAssignment", "IsForPalletCreation", "IsForPalletStatusChange", "IsForQuiltStatusChange", "IsForReconcile", "IsInStockInventoryFilter", "QuiltStatusId", "RoleConfigurationId" },
                values: new object[,]
                {
                    { 121, true, true, false, true, false, false, false, false, 1, 11 },
                    { 122, true, true, false, false, false, false, false, false, 2, 11 },
                    { 123, true, true, false, false, false, false, false, false, 3, 11 },
                    { 124, true, false, false, false, false, false, false, false, 4, 11 },
                    { 125, true, false, false, false, false, false, false, false, 5, 11 },
                    { 126, true, true, false, false, false, true, false, false, 6, 11 },
                    { 127, true, true, false, false, false, true, false, false, 7, 11 },
                    { 128, true, true, false, false, false, true, false, false, 8, 11 },
                    { 129, true, false, false, false, false, false, false, false, 9, 11 },
                    { 130, true, false, false, false, false, false, false, false, 10, 11 },
                    { 131, true, false, false, false, false, false, false, false, 11, 11 },
                    { 132, true, true, false, false, false, false, false, false, 12, 11 }
                });

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 90, true, 121, true, 1, 2 },
                    { 91, false, 121, true, 2, 4 },
                    { 92, false, 126, true, 2, 4 },
                    { 93, false, 128, true, 2, 4 },
                    { 94, false, 132, true, 2, 4 },
                    { 95, false, 127, true, 2, 4 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
