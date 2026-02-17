using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class InActiveAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedDate",
                table: "Quilts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                table: "QuiltStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[] { 12, "InActive" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DropColumn(
                name: "AssignedDate",
                table: "Quilts");
        }
    }
}
