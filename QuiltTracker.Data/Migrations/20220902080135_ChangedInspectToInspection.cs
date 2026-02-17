using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangedInspectToInspection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Status",
                value: "Inspection");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Status",
                value: "Inspect");
        }
    }
}
