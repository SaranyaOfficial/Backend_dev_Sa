using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AllowingConsignedForCustomerUsers2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 98,
                column: "IncreseEOLCount",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 99,
                column: "IncreseEOLCount",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 100,
                column: "IncreseEOLCount",
                value: false);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 101,
                column: "IncreseEOLCount",
                value: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 98,
                column: "IncreseEOLCount",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 99,
                column: "IncreseEOLCount",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 100,
                column: "IncreseEOLCount",
                value: true);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 101,
                column: "IncreseEOLCount",
                value: true);
        }
    }
}
