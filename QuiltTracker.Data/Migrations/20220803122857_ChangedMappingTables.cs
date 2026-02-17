using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangedMappingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_QuiltMappings_QuiltId",
                table: "QuiltMappings",
                column: "QuiltId");

            migrationBuilder.CreateIndex(
                name: "IX_PalletMappings_PalletId",
                table: "PalletMappings",
                column: "PalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Pallets_PalletId",
                table: "PalletMappings",
                column: "PalletId",
                principalTable: "Pallets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltMappings_Quilts_QuiltId",
                table: "QuiltMappings",
                column: "QuiltId",
                principalTable: "Quilts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Pallets_PalletId",
                table: "PalletMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_Quilts_QuiltId",
                table: "QuiltMappings");

            migrationBuilder.DropIndex(
                name: "IX_QuiltMappings_QuiltId",
                table: "QuiltMappings");

            migrationBuilder.DropIndex(
                name: "IX_PalletMappings_PalletId",
                table: "PalletMappings");
        }
    }
}
