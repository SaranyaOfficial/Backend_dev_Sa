using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class Nicknamecolumnadded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderNickNameId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNickNameId",
                table: "Orders",
                column: "OrderNickNameId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_OrderNickName_OrderNickNameId",
                table: "Orders",
                column: "OrderNickNameId",
                principalTable: "OrderNickName",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_OrderNickName_OrderNickNameId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderNickNameId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderNickNameId",
                table: "Orders");
        }
    }
}
