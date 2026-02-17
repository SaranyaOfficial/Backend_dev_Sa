using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ShipmentOptimizationChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Quilts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Pallets",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_SerialNumber",
                table: "Quilts",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Pallets_SerialNumber",
                table: "Pallets",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PalletMappings_ShipmentId",
                table: "PalletMappings",
                column: "ShipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Shipments_ShipmentId",
                table: "PalletMappings",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Shipments_ShipmentId",
                table: "PalletMappings");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_SerialNumber",
                table: "Quilts");

            migrationBuilder.DropIndex(
                name: "IX_Pallets_SerialNumber",
                table: "Pallets");

            migrationBuilder.DropIndex(
                name: "IX_PalletMappings_ShipmentId",
                table: "PalletMappings");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Quilts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Pallets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
