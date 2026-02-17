using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddActiveQuiltStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "QuiltStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[] { 11, "Active" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
