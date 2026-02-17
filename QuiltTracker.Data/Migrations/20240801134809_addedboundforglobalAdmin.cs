using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class addedboundforglobalAdmin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 62, true, 6, 11 });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 63, true, 7, 11 });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[] { 64, true, 8, 11 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 64);
        }
    }
}
