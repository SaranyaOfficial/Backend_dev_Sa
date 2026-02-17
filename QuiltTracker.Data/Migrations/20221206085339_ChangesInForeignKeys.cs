using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangesInForeignKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_QuiltStatusId",
                table: "QuiltLocations",
                column: "QuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_ShipmentId",
                table: "QuiltLocations",
                column: "ShipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltLocations_QuiltStatuses_QuiltStatusId",
                table: "QuiltLocations",
                column: "QuiltStatusId",
                principalTable: "QuiltStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltLocations_Shipments_ShipmentId",
                table: "QuiltLocations",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltLocations_QuiltStatuses_QuiltStatusId",
                table: "QuiltLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltLocations_Shipments_ShipmentId",
                table: "QuiltLocations");

            migrationBuilder.DropIndex(
                name: "IX_QuiltLocations_QuiltStatusId",
                table: "QuiltLocations");

            migrationBuilder.DropIndex(
                name: "IX_QuiltLocations_ShipmentId",
                table: "QuiltLocations");
        }
    }
}
