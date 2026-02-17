using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class PalletChangesForCAandLA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Orders_OrderId",
                table: "PalletMappings");

            migrationBuilder.AddColumn<bool>(
                name: "CreatedByCompany",
                table: "Pallets",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PalletMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PalletMappings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "PalletMappings",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Orders_OrderId",
                table: "PalletMappings",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PalletMappings_Orders_OrderId",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "CreatedByCompany",
                table: "Pallets");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "PalletMappings");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PalletMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PalletMappings_Orders_OrderId",
                table: "PalletMappings",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
