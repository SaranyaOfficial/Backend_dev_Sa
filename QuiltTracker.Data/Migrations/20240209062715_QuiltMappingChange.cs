using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class QuiltMappingChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoId",
                table: "QuiltMappings");

            migrationBuilder.RenameColumn(
                name: "OrderInfoId",
                table: "QuiltMappings",
                newName: "OrderInfoDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_QuiltMappings_OrderInfoId",
                table: "QuiltMappings",
                newName: "IX_QuiltMappings_OrderInfoDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoDetailId",
                table: "QuiltMappings",
                column: "OrderInfoDetailId",
                principalTable: "OrderInfoDetail",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoDetailId",
                table: "QuiltMappings");

            migrationBuilder.RenameColumn(
                name: "OrderInfoDetailId",
                table: "QuiltMappings",
                newName: "OrderInfoId");

            migrationBuilder.RenameIndex(
                name: "IX_QuiltMappings_OrderInfoDetailId",
                table: "QuiltMappings",
                newName: "IX_QuiltMappings_OrderInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoId",
                table: "QuiltMappings",
                column: "OrderInfoId",
                principalTable: "OrderInfoDetail",
                principalColumn: "Id");
        }
    }
}
