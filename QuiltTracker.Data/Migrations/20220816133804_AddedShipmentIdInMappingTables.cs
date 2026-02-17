using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedShipmentIdInMappingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Locations_DestinationLocationId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Locations_SourceLocationId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Quilts_QuiltId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_DestinationLocationId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_QuiltId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_SourceLocationId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DestinationLocationId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "SourceLocationId",
                table: "Shipments");

            migrationBuilder.RenameColumn(
                name: "QuiltId",
                table: "Shipments",
                newName: "SourceId");

            migrationBuilder.AddColumn<int>(
                name: "DestinationId",
                table: "Shipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShipmentId",
                table: "QuiltMappings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShipmentId",
                table: "QuiltLocations",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DestinationId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ShipmentId",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "ShipmentId",
                table: "QuiltLocations");

            migrationBuilder.RenameColumn(
                name: "SourceId",
                table: "Shipments",
                newName: "QuiltId");

            migrationBuilder.AddColumn<int>(
                name: "DestinationLocationId",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceLocationId",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_DestinationLocationId",
                table: "Shipments",
                column: "DestinationLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_QuiltId",
                table: "Shipments",
                column: "QuiltId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_SourceLocationId",
                table: "Shipments",
                column: "SourceLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Locations_DestinationLocationId",
                table: "Shipments",
                column: "DestinationLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Locations_SourceLocationId",
                table: "Shipments",
                column: "SourceLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Quilts_QuiltId",
                table: "Shipments",
                column: "QuiltId",
                principalTable: "Quilts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
