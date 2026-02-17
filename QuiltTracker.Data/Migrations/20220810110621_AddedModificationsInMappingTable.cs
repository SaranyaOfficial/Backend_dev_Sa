using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedModificationsInMappingTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Locations_LocationId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_LocationId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Shipments");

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

            migrationBuilder.AddColumn<bool>(
                name: "AssignedToCustomer",
                table: "Quilts",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AssignedToCustomer",
                table: "Pallets",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuiltLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    QuiltId = table.Column<int>(type: "int", nullable: false),
                    QuiltStatusId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltLocations_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuiltLocations_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuiltLocations_Quilts_QuiltId",
                        column: x => x.QuiltId,
                        principalTable: "Quilts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_DestinationLocationId",
                table: "Shipments",
                column: "DestinationLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_SourceLocationId",
                table: "Shipments",
                column: "SourceLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_LocationId",
                table: "QuiltLocations",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_OrderId",
                table: "QuiltLocations",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_QuiltId",
                table: "QuiltLocations",
                column: "QuiltId");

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Locations_DestinationLocationId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Locations_SourceLocationId",
                table: "Shipments");

            migrationBuilder.DropTable(
                name: "QuiltLocations");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_DestinationLocationId",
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

            migrationBuilder.DropColumn(
                name: "AssignedToCustomer",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "AssignedToCustomer",
                table: "Pallets");

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Shipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_LocationId",
                table: "Shipments",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Locations_LocationId",
                table: "Shipments",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
