using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class CorrectedReportTypeName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Last Location Quilt Details");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Last location Quilt details");
        }
    }
}
