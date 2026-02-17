using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ModificationInLoginActivityTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReceived",
                table: "LogInHistory",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsShipped",
                table: "LogInHistory",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReceivedCount",
                table: "LoginActivityDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShippedCount",
                table: "LoginActivityDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReceived",
                table: "LogInHistory");

            migrationBuilder.DropColumn(
                name: "IsShipped",
                table: "LogInHistory");

            migrationBuilder.DropColumn(
                name: "ReceivedCount",
                table: "LoginActivityDetail");

            migrationBuilder.DropColumn(
                name: "ShippedCount",
                table: "LoginActivityDetail");
        }
    }
}
