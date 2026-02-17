using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ShipmentChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PONum",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "AirWayBillNo",
                table: "Shipments",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirWayBillNo",
                table: "Shipments");

            migrationBuilder.AddColumn<string>(
                name: "PONum",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
