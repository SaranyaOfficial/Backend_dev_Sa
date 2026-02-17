using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddShipmentETAs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShipmentETAs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ETA = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentETAs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ShipmentETAs",
                columns: new[] { "Id", "ETA" },
                values: new object[,]
                {
                    { 1, "Unknown" },
                    { 2, "1-2 days" },
                    { 3, "3-5 days" },
                    { 4, "6-10 days" },
                    { 5, "More than 10 days" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShipmentETAs");
        }
    }
}
