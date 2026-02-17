using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class mfgLocationAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MfgLocationId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_MfgLocationId",
                table: "Quilts",
                column: "MfgLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quilts_Locations_MfgLocationId",
                table: "Quilts",
                column: "MfgLocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quilts_Locations_MfgLocationId",
                table: "Quilts");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_MfgLocationId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "MfgLocationId",
                table: "Quilts");
        }
    }
}
