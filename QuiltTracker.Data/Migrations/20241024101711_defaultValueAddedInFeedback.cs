using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class defaultValueAddedInFeedback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MobilePlatform",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[] { 3, true, "-1", "None" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MobilePlatform",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
