using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddMaxDayToShipmentETA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxDay",
                table: "ShipmentETAs",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ShipmentETAs",
                keyColumn: "Id",
                keyValue: 2,
                column: "MaxDay",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ShipmentETAs",
                keyColumn: "Id",
                keyValue: 3,
                column: "MaxDay",
                value: 5);

            migrationBuilder.UpdateData(
                table: "ShipmentETAs",
                keyColumn: "Id",
                keyValue: 4,
                column: "MaxDay",
                value: 10);

            migrationBuilder.UpdateData(
                table: "ShipmentETAs",
                keyColumn: "Id",
                keyValue: 5,
                column: "MaxDay",
                value: 11);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxDay",
                table: "ShipmentETAs");
        }
    }
}
