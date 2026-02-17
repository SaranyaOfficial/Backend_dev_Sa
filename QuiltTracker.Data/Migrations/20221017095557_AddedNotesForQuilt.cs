using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedNotesForQuilt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MasterQuiltTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MasterQuiltTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MasterQuiltTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MasterQuiltTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Quilts",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Quilts");

            migrationBuilder.InsertData(
                table: "MasterQuiltTypes",
                columns: new[] { "Id", "Type" },
                values: new object[,]
                {
                    { 1, "CQ" },
                    { 2, "BQ" },
                    { 3, "PQ" },
                    { 4, "TP" }
                });

            migrationBuilder.InsertData(
                table: "QuiltTypes",
                columns: new[] { "Id", "MasterQuiltTypeId", "Type" },
                values: new object[,]
                {
                    { 1, 1, "CQ28" },
                    { 2, 1, "CQ36" },
                    { 3, 2, "BQ20" },
                    { 4, 3, "PQS4" },
                    { 5, 3, "PQ72" },
                    { 6, 4, "TP02" },
                    { 7, 4, "TP04" },
                    { 8, 4, "TP06" },
                    { 9, 4, "TP08" },
                    { 10, 4, "TP24" }
                });
        }
    }
}
