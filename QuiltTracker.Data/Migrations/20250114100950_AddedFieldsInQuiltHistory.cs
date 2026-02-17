using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedFieldsInQuiltHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "QuiltHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "QuiltHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PalletId",
                table: "QuiltHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuiltStatusId",
                table: "QuiltHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShipmentId",
                table: "QuiltHistory",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_CustomerId",
                table: "QuiltHistory",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_LocationId",
                table: "QuiltHistory",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_PalletId",
                table: "QuiltHistory",
                column: "PalletId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_QuiltStatusId",
                table: "QuiltHistory",
                column: "QuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_ShipmentId",
                table: "QuiltHistory",
                column: "ShipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltHistory_Customers_CustomerId",
                table: "QuiltHistory",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltHistory_Locations_LocationId",
                table: "QuiltHistory",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltHistory_Pallets_PalletId",
                table: "QuiltHistory",
                column: "PalletId",
                principalTable: "Pallets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltHistory_QuiltStatuses_QuiltStatusId",
                table: "QuiltHistory",
                column: "QuiltStatusId",
                principalTable: "QuiltStatuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltHistory_Shipments_ShipmentId",
                table: "QuiltHistory",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltHistory_Customers_CustomerId",
                table: "QuiltHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltHistory_Locations_LocationId",
                table: "QuiltHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltHistory_Pallets_PalletId",
                table: "QuiltHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltHistory_QuiltStatuses_QuiltStatusId",
                table: "QuiltHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltHistory_Shipments_ShipmentId",
                table: "QuiltHistory");

            migrationBuilder.DropIndex(
                name: "IX_QuiltHistory_CustomerId",
                table: "QuiltHistory");

            migrationBuilder.DropIndex(
                name: "IX_QuiltHistory_LocationId",
                table: "QuiltHistory");

            migrationBuilder.DropIndex(
                name: "IX_QuiltHistory_PalletId",
                table: "QuiltHistory");

            migrationBuilder.DropIndex(
                name: "IX_QuiltHistory_QuiltStatusId",
                table: "QuiltHistory");

            migrationBuilder.DropIndex(
                name: "IX_QuiltHistory_ShipmentId",
                table: "QuiltHistory");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "QuiltHistory");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "QuiltHistory");

            migrationBuilder.DropColumn(
                name: "PalletId",
                table: "QuiltHistory");

            migrationBuilder.DropColumn(
                name: "QuiltStatusId",
                table: "QuiltHistory");

            migrationBuilder.DropColumn(
                name: "ShipmentId",
                table: "QuiltHistory");
        }
    }
}
