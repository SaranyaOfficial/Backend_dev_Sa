using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AdditionOfLocationInQuilt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_LocationId",
                table: "Quilts",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quilts_Locations_LocationId",
                table: "Quilts",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quilts_Locations_LocationId",
                table: "Quilts");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_LocationId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Quilts");
        }
    }
}
