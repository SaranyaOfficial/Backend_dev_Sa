using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class continentChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CountryContinentMapping",
                keyColumn: "Id",
                keyValue: 22,
                column: "ContinentId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "CountryContinentMapping",
                keyColumn: "Id",
                keyValue: 28,
                column: "ContinentId",
                value: 1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CountryContinentMapping",
                keyColumn: "Id",
                keyValue: 22,
                column: "ContinentId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "CountryContinentMapping",
                keyColumn: "Id",
                keyValue: 28,
                column: "ContinentId",
                value: 8);
        }
    }
}
