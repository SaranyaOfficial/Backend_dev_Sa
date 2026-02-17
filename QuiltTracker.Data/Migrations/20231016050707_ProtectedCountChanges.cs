using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ProtectedCountChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPrivate",
                table: "Orders");

            migrationBuilder.AddColumn<int>(
                name: "ProtectedCount",
                table: "Quilts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "AllowReverse",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EOL",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "SpecialCustomer",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProtectedCount",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "AllowReverse",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "EOL",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Message",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "SpecialCustomer",
                table: "Customers");

            migrationBuilder.AddColumn<bool>(
                name: "IsPrivate",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
