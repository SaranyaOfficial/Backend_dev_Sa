using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class fieldsAddedinJiraFeedback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "File",
                table: "JiraFeedback",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "IsCreated",
                table: "JiraFeedback",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsUploaded",
                table: "JiraFeedback",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IssueKey",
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JiraFeedback_AspNetUsers_UserId",
                table: "JiraFeedback");

            migrationBuilder.DropIndex(
                name: "IX_JiraFeedback_UserId",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "IsCreated",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "IsUploaded",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "IssueKey",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "JiraFeedback");

            migrationBuilder.AlterColumn<string>(
                name: "File",
                table: "JiraFeedback",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
