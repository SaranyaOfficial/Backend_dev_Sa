using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ModificationsAsPerTheRequirements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Pallets_PalletId",
                table: "PalletMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_Quilts_QuiltId",
                table: "QuiltMappings");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "QuiltId",
                table: "QuiltMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Pallets",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PalletId",
                table: "PalletMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Pallets_PalletId",
                table: "PalletMappings",
                column: "PalletId",
                principalTable: "Pallets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltMappings_Quilts_QuiltId",
                table: "QuiltMappings",
                column: "QuiltId",
                principalTable: "Quilts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Pallets_PalletId",
                table: "PalletMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_Quilts_QuiltId",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Pallets");

            migrationBuilder.AlterColumn<int>(
                name: "QuiltId",
                table: "QuiltMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PalletId",
                table: "PalletMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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
    }
}
