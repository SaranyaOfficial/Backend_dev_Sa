using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ColumnRemovedFeedback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JiraFeedback_AspNetUsers_UserId",
                table: "JiraFeedback");

            migrationBuilder.DropIndex(
                name: "IX_JiraFeedback_UserId",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "Reporter",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "JiraFeedback");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Reporter",
                table: "JiraFeedback",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "JiraFeedback",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_UserId",
                table: "JiraFeedback",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_JiraFeedback_AspNetUsers_UserId",
                table: "JiraFeedback",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
