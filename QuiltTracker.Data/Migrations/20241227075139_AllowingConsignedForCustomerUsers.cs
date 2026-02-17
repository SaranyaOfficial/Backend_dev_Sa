using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AllowingConsignedForCustomerUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ShipmentConfiguration",
                columns: new[] { "Id", "IncreseEOLCount", "InventoryStatusConfigurationId", "IsActive", "ShipmentTypeId", "ToLocationTypeId" },
                values: new object[,]
                {
                    { 97, false, 25, true, 3, 3 },
                    { 98, true, 37, true, 3, 2 },
                    { 99, true, 37, true, 3, 3 },
                    { 100, true, 49, true, 3, 2 },
                    { 101, true, 49, true, 3, 3 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 101);
        }
    }
}
