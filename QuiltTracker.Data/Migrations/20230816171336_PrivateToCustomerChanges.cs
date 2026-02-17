using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class PrivateToCustomerChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Quilts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[,]
                {
                    { 19, true, 6, 1 },
                    { 20, true, 7, 1 },
                    { 21, true, 8, 1 },
                    { 22, true, 6, 2 },
                    { 23, true, 7, 2 },
                    { 24, true, 8, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_CustomerId",
                table: "Quilts",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quilts_Customers_CustomerId",
                table: "Quilts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quilts_Customers_CustomerId",
                table: "Quilts");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_CustomerId",
                table: "Quilts");

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Quilts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
