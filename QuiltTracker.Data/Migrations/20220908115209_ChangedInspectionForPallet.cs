using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangedInspectionForPallet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PalletStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Status",
                value: "Inspection");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PalletStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Status",
                value: "Inspect");
        }
    }
}
