using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RoleShipmentInventoryConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RoleConfiguration",
                columns: new[] { "Id", "AllowMockPalletShipment", "AssignAndShipAllowed", "IsActive", "RoleId", "ShipmentLocationTypeId", "ValidateUserMapping" },
                values: new object[,]
                {
                    { 7, false, true, true, 7, null, true },
                    { 8, false, true, true, 8, null, true },
                    { 9, false, true, true, 9, 4, false },
                    { 10, false, true, true, 10, null, true }
                });

            migrationBuilder.InsertData(
                table: "InventoryStatusConfiguration",
                columns: new[] { "Id", "IsActive", "IsAssignedInventoryFilter", "IsForAssignment", "IsForPalletCreation", "IsForPalletStatusChange", "IsForQuiltStatusChange", "IsForReconcile", "IsInStockInventoryFilter", "QuiltStatusId", "RoleConfigurationId" },
                values: new object[,]
                {
                    { 73, true, true, false, true, false, false, false, true, 1, 7 },
                    { 74, true, true, false, false, false, false, false, true, 2, 7 },
                    { 75, true, true, false, false, false, false, false, false, 3, 7 },
                    { 76, true, false, false, false, false, false, false, false, 4, 7 },
                    { 77, true, false, false, false, false, false, false, false, 5, 7 },
                    { 78, true, false, false, false, false, false, false, false, 6, 7 },
                    { 79, true, false, false, false, false, false, false, false, 7, 7 },
                    { 80, true, false, false, false, false, false, false, false, 8, 7 },
                    { 81, true, false, false, false, false, false, false, false, 9, 7 },
                    { 82, true, false, false, false, false, false, false, false, 10, 7 },
                    { 83, true, false, false, false, false, false, false, false, 11, 7 },
                    { 84, true, false, false, false, false, false, false, false, 12, 7 },
                    { 85, true, true, false, true, false, false, false, true, 1, 8 },
                    { 86, true, true, false, false, false, false, false, true, 2, 8 },
                    { 87, true, true, false, false, false, false, false, false, 3, 8 },
                    { 88, true, false, false, false, false, false, false, false, 4, 8 },
                    { 89, true, false, false, false, false, false, false, false, 5, 8 },
                    { 90, true, false, false, false, false, false, false, false, 6, 8 },
                    { 91, true, false, false, false, false, false, false, false, 7, 8 },
                    { 92, true, false, false, false, false, false, false, false, 8, 8 },
                    { 93, true, false, false, false, false, false, false, false, 9, 8 },
                    { 94, true, false, false, false, false, false, false, false, 10, 8 },
                    { 95, true, false, false, false, false, false, false, false, 11, 8 },
                    { 96, true, false, false, false, false, false, false, false, 12, 8 },
                    { 97, true, true, false, true, false, false, false, true, 1, 9 },
                    { 98, true, true, false, false, false, false, false, true, 2, 9 },
                    { 99, true, true, false, false, false, false, false, false, 3, 9 },
                    { 100, true, false, false, false, false, false, false, false, 4, 9 },
                    { 101, true, false, false, false, false, false, false, false, 5, 9 },
                    { 102, true, false, false, false, false, false, false, false, 6, 9 },
                    { 103, true, false, false, false, false, false, false, false, 7, 9 },
                    { 104, true, false, false, false, false, false, false, false, 8, 9 },
                    { 105, true, false, false, false, false, false, false, false, 9, 9 },
                    { 106, true, false, false, false, false, false, false, false, 10, 9 },
                    { 107, true, false, false, false, false, false, false, false, 11, 9 },
                    { 108, true, false, false, false, false, false, false, false, 12, 9 },
                    { 109, true, true, false, true, false, false, false, true, 1, 10 },
                    { 110, true, true, false, false, false, false, false, true, 2, 10 },
                    { 111, true, true, false, false, false, false, false, false, 3, 10 },
                    { 112, true, false, false, false, false, false, false, false, 4, 10 },
                    { 113, true, false, false, false, false, false, false, false, 5, 10 },
                    { 114, true, false, false, false, false, false, false, false, 6, 10 }
                });

            migrationBuilder.InsertData(
                table: "InventoryStatusConfiguration",
                columns: new[] { "Id", "IsActive", "IsAssignedInventoryFilter", "IsForAssignment", "IsForPalletCreation", "IsForPalletStatusChange", "IsForQuiltStatusChange", "IsForReconcile", "IsInStockInventoryFilter", "QuiltStatusId", "RoleConfigurationId" },
                values: new object[,]
                {
                    { 115, true, false, false, false, false, false, false, false, 7, 10 },
                    { 116, true, false, false, false, false, false, false, false, 8, 10 },
                    { 117, true, false, false, false, false, false, false, false, 9, 10 },
                    { 118, true, false, false, false, false, false, false, false, 10, 10 },
                    { 119, true, false, false, false, false, false, false, false, 11, 10 },
                    { 120, true, false, false, false, false, false, false, false, 12, 10 }
                });

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 26, false, 73, true, 3, 2 },
                    { 27, false, 73, true, 3, 3 },
                    { 28, false, 85, true, 3, 2 },
                    { 29, false, 85, true, 3, 3 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
