using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class seedAddednew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Quilts on Hand");

            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Quilts Inbound");

            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Quilts Outbound");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "On Hand");

            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Inbound");

            migrationBuilder.UpdateData(
                table: "ReportTypes",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Outbound");
        }
    }
}
