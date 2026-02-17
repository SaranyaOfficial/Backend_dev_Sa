using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedPartNumberForOrderInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PartNumberId",
                table: "OrderInfo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuiltsRemaining",
                table: "OrderInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OrderInfo_PartNumberId",
                table: "OrderInfo",
                column: "PartNumberId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderInfo_InventoryMappings_PartNumberId",
                table: "OrderInfo",
                column: "PartNumberId",
                principalTable: "InventoryMappings",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderInfo_InventoryMappings_PartNumberId",
                table: "OrderInfo");

            migrationBuilder.DropIndex(
                name: "IX_OrderInfo_PartNumberId",
                table: "OrderInfo");

            migrationBuilder.DropColumn(
                name: "PartNumberId",
                table: "OrderInfo");

            migrationBuilder.DropColumn(
                name: "QuiltsRemaining",
                table: "OrderInfo");
        }
    }
}
