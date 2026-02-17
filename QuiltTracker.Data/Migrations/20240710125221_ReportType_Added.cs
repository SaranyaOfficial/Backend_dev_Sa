using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ReportType_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 42, true, 10, 3 });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 43, true, 10, 6 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 43);
        }
    }
}
