using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedShipToInOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShipToId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderLine",
                table: "OrderInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ShipToId",
                table: "Orders",
                column: "ShipToId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Locations_ShipToId",
                table: "Orders",
                column: "ShipToId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Locations_ShipToId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_ShipToId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ShipToId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderLine",
                table: "OrderInfo");
        }
    }
}
