using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RemovingExtraReportFromCustomerManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 52,
                column: "IsActive",
                value: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 52,
                column: "IsActive",
                value: true);
        }
    }
}
