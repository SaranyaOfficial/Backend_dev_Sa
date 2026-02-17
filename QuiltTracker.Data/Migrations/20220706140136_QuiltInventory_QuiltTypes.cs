using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class QuiltInventory_QuiltTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuiltTypeId",
                table: "OrderInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuiltTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltTypes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "QuiltTypes",
                columns: new[] { "Id", "Type" },
                values: new object[,]
                {
                    { 1, "CQ28" },
                    { 2, "CQ36" },
                    { 3, "BQ20" },
                    { 4, "PQS4" },
                    { 5, "PQ72" },
                    { 6, "TP02" },
                    { 7, "TP04" },
                    { 8, "TP06" },
                    { 9, "TP08" },
                    { 10, "TP24" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderInfo_QuiltTypeId",
                table: "OrderInfo",
                column: "QuiltTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderInfo_QuiltTypes_QuiltTypeId",
                table: "OrderInfo",
                column: "QuiltTypeId",
                principalTable: "QuiltTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderInfo_QuiltTypes_QuiltTypeId",
                table: "OrderInfo");

            migrationBuilder.DropTable(
                name: "QuiltTypes");

            migrationBuilder.DropIndex(
                name: "IX_OrderInfo_QuiltTypeId",
                table: "OrderInfo");

            migrationBuilder.DropColumn(
                name: "QuiltTypeId",
                table: "OrderInfo");
        }
    }
}
