using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ModificationsInLoginHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastUsedTime",
                table: "LogInHistory",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoginSourceId",
                table: "LogInHistory",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "LogInHistory",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "LoginActivityDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogInHistoryId = table.Column<int>(type: "int", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    ShipmentId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginActivityDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginActivityDetail_LogInHistory_LogInHistoryId",
                        column: x => x.LogInHistoryId,
                        principalTable: "LogInHistory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoginActivityDetail_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoginActivityDetail_LogInHistoryId",
                table: "LoginActivityDetail",
                column: "LogInHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginActivityDetail_OrderId",
                table: "LoginActivityDetail",
                column: "OrderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginActivityDetail");

            migrationBuilder.DropColumn(
                name: "LastUsedTime",
                table: "LogInHistory");

            migrationBuilder.DropColumn(
                name: "LoginSourceId",
                table: "LogInHistory");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "LogInHistory");
        }
    }
}
