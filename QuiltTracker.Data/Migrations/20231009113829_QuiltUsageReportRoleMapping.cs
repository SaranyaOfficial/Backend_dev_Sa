using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class QuiltUsageReportRoleMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 25, true, 9, 1 });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 26, true, 9, 2 });

            migrationBuilder.InsertData(
                table: "ReportTypes",
                columns: new[] { "Id", "Name" },
                values: new object[] { 10, "User Activity" });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 27, true, 10, 1 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
