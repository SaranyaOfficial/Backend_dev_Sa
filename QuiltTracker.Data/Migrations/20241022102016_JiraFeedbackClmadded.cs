using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class JiraFeedbackClmadded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppModeId",
                table: "JiraFeedback",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MobilePlatformId",
                table: "JiraFeedback",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_AppModeId",
                table: "JiraFeedback",
                column: "AppModeId");

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_MobilePlatformId",
                table: "JiraFeedback",
                column: "MobilePlatformId");

            migrationBuilder.AddForeignKey(
                name: "FK_JiraFeedback_AppMode_AppModeId",
                table: "JiraFeedback",
                column: "AppModeId",
                principalTable: "AppMode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JiraFeedback_MobilePlatform_MobilePlatformId",
                table: "JiraFeedback",
                column: "MobilePlatformId",
                principalTable: "MobilePlatform",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JiraFeedback_AppMode_AppModeId",
                table: "JiraFeedback");

            migrationBuilder.DropForeignKey(
                name: "FK_JiraFeedback_MobilePlatform_MobilePlatformId",
                table: "JiraFeedback");

            migrationBuilder.DropIndex(
                name: "IX_JiraFeedback_AppModeId",
                table: "JiraFeedback");

            migrationBuilder.DropIndex(
                name: "IX_JiraFeedback_MobilePlatformId",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "AppModeId",
                table: "JiraFeedback");

            migrationBuilder.DropColumn(
                name: "MobilePlatformId",
                table: "JiraFeedback");
        }
    }
}
