using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangeInCustomerTypeApi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CustomerType",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Leased");

            migrationBuilder.UpdateData(
                table: "CustomerType",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Purchased");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CustomerType",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Purchased");

            migrationBuilder.UpdateData(
                table: "CustomerType",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Leased");
        }
    }
}
