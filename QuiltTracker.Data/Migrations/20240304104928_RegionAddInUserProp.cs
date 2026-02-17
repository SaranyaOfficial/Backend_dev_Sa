using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RegionAddInUserProp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "UserProperties",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 31, false, 97, true, 3, 2 },
                    { 32, false, 97, true, 3, 3 },
                    { 33, false, 97, true, 3, 4 },
                    { 34, false, 97, true, 1, 2 },
                    { 35, false, 97, true, 1, 3 },
                    { 36, false, 97, true, 1, 4 },
                    { 37, false, 109, true, 3, 2 },
                    { 38, false, 109, true, 3, 3 },
                    { 39, false, 109, true, 3, 4 },
                    { 40, false, 109, true, 1, 2 },
                    { 41, false, 109, true, 1, 3 },
                    { 42, false, 109, true, 1, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserProperties_RegionId",
                table: "UserProperties",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProperties_Company_RegionId",
                table: "UserProperties",
                column: "RegionId",
                principalTable: "Company",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProperties_Company_RegionId",
                table: "UserProperties");

            migrationBuilder.DropIndex(
                name: "IX_UserProperties_RegionId",
                table: "UserProperties");

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 38);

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

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "UserProperties");
        }
    }
}
