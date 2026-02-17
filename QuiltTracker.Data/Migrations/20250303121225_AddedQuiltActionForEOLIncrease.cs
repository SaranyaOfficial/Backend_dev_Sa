using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedQuiltActionForEOLIncrease : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "QuiltAction",
                columns: new[] { "Id", "Action", "IsActive" },
                values: new object[] { 13, "EOL Increased By", true });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "QuiltAction",
                keyColumn: "Id",
                keyValue: 13);
        }
    }
}
