using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class TableReplenishment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EmailScenarios",
                columns: new[] { "Id", "Name" },
                values: new object[] { 6, "Replenishment" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EmailScenarios",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
