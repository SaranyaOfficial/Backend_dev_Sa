using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class columnremovefromthreshold : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_PartNumberId",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "PartNumber",
                table: "LocationThreshold");

            migrationBuilder.RenameColumn(
                name: "PartNumberId",
                table: "LocationThreshold",
                newName: "InventoryId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationThreshold_PartNumberId",
                table: "LocationThreshold",
                newName: "IX_LocationThreshold_InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_InventoryId",
                table: "LocationThreshold",
                column: "InventoryId",
                principalTable: "InventoryMappings",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_InventoryId",
                table: "LocationThreshold");

            migrationBuilder.RenameColumn(
                name: "InventoryId",
                table: "LocationThreshold",
                newName: "PartNumberId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationThreshold_InventoryId",
                table: "LocationThreshold",
                newName: "IX_LocationThreshold_PartNumberId");

            migrationBuilder.AddColumn<string>(
                name: "PartNumber",
                table: "LocationThreshold",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_PartNumberId",
                table: "LocationThreshold",
                column: "PartNumberId",
                principalTable: "InventoryMappings",
                principalColumn: "Id");
        }
    }
}
