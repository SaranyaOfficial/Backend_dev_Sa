using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedQuiltInShipment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuiltId",
                table: "Shipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_QuiltId",
                table: "Shipments",
                column: "QuiltId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Quilts_QuiltId",
                table: "Shipments",
                column: "QuiltId",
                principalTable: "Quilts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Quilts_QuiltId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_QuiltId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "QuiltId",
                table: "Shipments");
        }
    }
}
