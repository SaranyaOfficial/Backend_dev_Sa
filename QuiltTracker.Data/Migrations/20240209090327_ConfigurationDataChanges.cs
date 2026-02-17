using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ConfigurationDataChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "1", "Master Admin", "Master Admin" },
                    { 2, "2", "Warehouse User", "Warehouse User" },
                    { 3, "3", "Customer Admin", "Customer Admin" },
                    { 4, "4", "Customer Manager", "Customer Manager" },
                    { 5, "5", "Customer User", "Customer User" },
                    { 6, "6", "Consignment Admin", "Consignment Admin" },
                    { 7, "7", "Consignment Manager", "Consignment Manager" },
                    { 8, "8", "Consignment User", "Consignment User" },
                    { 9, "9", "Service Center Manager", "Service Center Manager" },
                    { 10, "10", "Service Center User", "Service Center User" }
                });

            migrationBuilder.InsertData(
                table: "RoleConfiguration",
                columns: new[] { "Id", "AllowMockPalletShipment", "AssignAndShipAllowed", "IsActive", "RoleId", "ShipmentLocationTypeId", "ValidateUserMapping" },
                values: new object[,]
                {
                    { 1, false, true, true, 1, 1, false },
                    { 2, false, true, true, 2, null, true },
                    { 3, true, false, true, 3, null, true },
                    { 4, true, false, true, 4, null, true },
                    { 5, true, false, true, 5, null, true },
                    { 6, false, true, true, 6, 3, false }
                });

            migrationBuilder.InsertData(
                table: "InventoryStatusConfiguration",
                columns: new[] { "Id", "IsActive", "IsAssignedInventoryFilter", "IsForAssignment", "IsForPalletCreation", "IsForPalletStatusChange", "IsForQuiltStatusChange", "IsForReconcile", "IsInStockInventoryFilter", "QuiltStatusId", "RoleConfigurationId" },
                values: new object[,]
                {
                    { 1, true, true, false, false, false, false, true, false, 1, 1 },
                    { 2, true, true, false, false, false, false, true, false, 2, 1 },
                    { 3, true, true, false, false, false, false, false, false, 3, 1 },
                    { 4, true, false, true, true, true, true, false, true, 4, 1 },
                    { 5, true, false, false, true, true, true, false, true, 5, 1 },
                    { 6, true, false, false, true, true, true, false, true, 6, 1 },
                    { 7, true, false, false, true, true, true, true, true, 7, 1 },
                    { 8, true, false, false, true, true, true, true, true, 8, 1 },
                    { 9, true, false, false, true, true, true, false, true, 9, 1 },
                    { 10, true, false, false, true, true, true, true, true, 10, 1 },
                    { 11, true, false, false, false, false, false, true, false, 11, 1 },
                    { 12, true, false, false, false, false, false, true, false, 12, 1 },
                    { 13, true, true, false, false, false, false, true, false, 1, 2 },
                    { 14, true, true, false, false, false, false, true, false, 2, 2 },
                    { 15, true, true, false, false, false, false, false, false, 3, 2 },
                    { 16, true, false, true, true, true, true, false, true, 4, 2 },
                    { 17, true, false, false, true, true, true, false, true, 5, 2 },
                    { 18, true, false, false, true, true, true, false, true, 6, 2 },
                    { 19, true, false, false, true, true, true, true, true, 7, 2 },
                    { 20, true, false, false, true, true, true, true, true, 8, 2 },
                    { 21, true, false, false, true, true, true, false, true, 9, 2 },
                    { 22, true, false, false, true, true, true, true, true, 10, 2 },
                    { 23, true, false, false, false, false, false, true, false, 11, 2 },
                    { 24, true, false, false, false, false, false, true, false, 12, 2 },
                    { 25, true, true, false, true, false, false, false, false, 1, 3 },
                    { 26, true, true, false, false, false, false, false, false, 2, 3 },
                    { 27, true, true, false, false, false, false, false, false, 3, 3 },
                    { 28, true, false, false, false, false, false, false, false, 4, 3 },
                    { 29, true, false, false, false, false, false, false, false, 5, 3 },
                    { 30, true, true, false, false, false, true, false, false, 6, 3 },
                    { 31, true, true, false, false, false, true, false, false, 7, 3 },
                    { 32, true, true, false, false, false, true, false, false, 8, 3 },
                    { 33, true, false, false, false, false, false, false, false, 9, 3 },
                    { 34, true, false, false, false, false, false, false, false, 10, 3 },
                    { 35, true, false, false, false, false, false, false, false, 11, 3 },
                    { 36, true, true, false, false, false, false, false, false, 12, 3 },
                    { 37, true, true, false, true, false, false, false, false, 1, 4 },
                    { 38, true, true, false, false, false, false, false, false, 2, 4 },
                    { 39, true, true, false, false, false, false, false, false, 3, 4 },
                    { 40, true, false, false, false, false, false, false, false, 4, 4 },
                    { 41, true, false, false, false, false, false, false, false, 5, 4 },
                    { 42, true, true, false, false, false, false, false, false, 6, 4 }
                });

            migrationBuilder.InsertData(
                table: "InventoryStatusConfiguration",
                columns: new[] { "Id", "IsActive", "IsAssignedInventoryFilter", "IsForAssignment", "IsForPalletCreation", "IsForPalletStatusChange", "IsForQuiltStatusChange", "IsForReconcile", "IsInStockInventoryFilter", "QuiltStatusId", "RoleConfigurationId" },
                values: new object[,]
                {
                    { 43, true, true, false, false, false, false, false, false, 7, 4 },
                    { 44, true, true, false, false, false, false, false, false, 8, 4 },
                    { 45, true, false, false, false, false, false, false, false, 9, 4 },
                    { 46, true, false, false, false, false, false, false, false, 10, 4 },
                    { 47, true, false, false, false, false, false, false, false, 11, 4 },
                    { 48, true, true, false, false, false, false, false, false, 12, 4 },
                    { 49, true, true, false, true, false, false, false, false, 1, 5 },
                    { 50, true, true, false, false, false, false, false, false, 2, 5 },
                    { 51, true, true, false, false, false, false, false, false, 3, 5 },
                    { 52, true, false, false, false, false, false, false, false, 4, 5 },
                    { 53, true, false, false, false, false, false, false, false, 5, 5 },
                    { 54, true, true, false, false, false, false, false, false, 6, 5 },
                    { 55, true, true, false, false, false, false, false, false, 7, 5 },
                    { 56, true, true, false, false, false, false, false, false, 8, 5 },
                    { 57, true, false, false, false, false, false, false, false, 9, 5 },
                    { 58, true, false, false, false, false, false, false, false, 10, 5 },
                    { 59, true, false, false, false, false, false, false, false, 11, 5 },
                    { 60, true, true, false, false, false, false, false, false, 12, 5 },
                    { 61, true, true, false, true, false, false, false, true, 1, 6 },
                    { 62, true, true, false, false, false, false, false, true, 2, 6 },
                    { 63, true, true, false, false, false, false, false, false, 3, 6 },
                    { 64, true, false, false, false, false, false, false, false, 4, 6 },
                    { 65, true, false, false, false, false, false, false, false, 5, 6 },
                    { 66, true, false, false, false, false, false, false, false, 6, 6 },
                    { 67, true, false, false, false, false, false, false, false, 7, 6 },
                    { 68, true, false, false, false, false, false, false, false, 8, 6 },
                    { 69, true, false, false, false, false, false, false, false, 9, 6 },
                    { 70, true, false, false, false, false, false, false, false, 10, 6 },
                    { 71, true, false, false, false, false, false, false, false, 11, 6 },
                    { 72, true, false, false, false, false, false, false, false, 12, 6 }
                });

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 1, false, 3, true, 3, 2 },
                    { 2, false, 4, true, 3, 2 },
                    { 3, false, 3, true, 3, 3 },
                    { 4, false, 4, true, 3, 3 },
                    { 5, false, 15, true, 3, 2 },
                    { 6, false, 16, true, 3, 2 },
                    { 7, false, 15, true, 3, 3 },
                    { 8, false, 16, true, 3, 3 },
                    { 9, true, 25, true, 1, 2 },
                    { 10, false, 25, true, 2, 1 },
                    { 11, false, 30, true, 2, 1 },
                    { 12, false, 32, true, 2, 1 },
                    { 13, false, 36, true, 2, 1 },
                    { 14, true, 37, true, 1, 2 },
                    { 15, false, 37, true, 2, 1 },
                    { 16, false, 42, true, 2, 1 },
                    { 17, false, 44, true, 2, 1 },
                    { 18, false, 48, true, 2, 1 },
                    { 19, true, 49, true, 1, 2 },
                    { 20, false, 49, true, 2, 1 },
                    { 21, false, 54, true, 2, 1 },
                    { 22, false, 56, true, 2, 1 },
                    { 23, false, 60, true, 2, 1 },
                    { 24, false, 61, true, 3, 2 },
                    { 25, false, 61, true, 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PalletMappings_LocationId",
                table: "PalletMappings",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Locations_LocationId",
                table: "PalletMappings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Locations_LocationId",
                table: "PalletMappings");

            migrationBuilder.DropIndex(
                name: "IX_PalletMappings_LocationId",
                table: "PalletMappings");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "InventoryStatusConfiguration",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
