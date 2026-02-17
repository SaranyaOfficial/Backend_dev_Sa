using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class InactiveChng : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 12,
                column: "Status",
                value: "Inactive");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 12,
                column: "Status",
                value: "InActive");
        }
    }
}
