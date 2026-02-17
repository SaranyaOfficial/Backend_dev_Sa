using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ShipmentSourceDestinationRef : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId2",
                table: "CustomerInventoryHistory",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInventoryHistory_LocationId2",
                table: "CustomerInventoryHistory",
                column: "LocationId2");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerInventoryHistory_Locations_LocationId2",
                table: "CustomerInventoryHistory",
                column: "LocationId2",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerInventoryHistory_Locations_LocationId2",
                table: "CustomerInventoryHistory");

            migrationBuilder.DropIndex(
                name: "IX_CustomerInventoryHistory_LocationId2",
                table: "CustomerInventoryHistory");

            migrationBuilder.DropColumn(
                name: "LocationId2",
                table: "CustomerInventoryHistory");
        }
    }
}
