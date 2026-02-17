using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class feedbacktableaddedNewtblq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Browser");

            migrationBuilder.DropTable(
                name: "IssueType");

            migrationBuilder.AlterColumn<string>(
                name: "JiraId",
                table: "Severity",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "Browsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JiraId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Browsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IssueTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JiraId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JiraFeedback",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IssueId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    Reporter = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrowsersId = table.Column<int>(type: "int", nullable: false),
                    OtherBrowser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contact = table.Column<long>(type: "bigint", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JiraFeedback", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JiraFeedback_Browsers_BrowsersId",
                        column: x => x.BrowsersId,
                        principalTable: "Browsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JiraFeedback_IssueTypes_IssueId",
                        column: x => x.IssueId,
                        principalTable: "IssueTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JiraFeedback_Severity_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "Severity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Browsers",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, "10473", "Chrome" },
                    { 2, true, "10474", "Safari" },
                    { 3, true, "10475", "Edge" },
                    { 4, true, "10476", "Firefox" },
                    { 5, true, "10477", "Opera" },
                    { 6, true, "-1", "Other" }
                });

            migrationBuilder.InsertData(
                table: "IssueTypes",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, "112", "Report a Bug" },
                    { 2, true, "114", "Submit a Complaint" },
                    { 3, true, "115", "Suggest an improvement" },
                    { 4, true, "113", "Other" }
                });

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "JiraId", "Name" },
                values: new object[] { "1", "Highest" });

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 2,
                column: "JiraId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 3,
                column: "JiraId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 4,
                column: "JiraId",
                value: "4");

            migrationBuilder.InsertData(
                table: "Severity",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[] { 5, true, "5", "Lowest" });

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_BrowsersId",
                table: "JiraFeedback",
                column: "BrowsersId");

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_IssueId",
                table: "JiraFeedback",
                column: "IssueId");

            migrationBuilder.CreateIndex(
                name: "IX_JiraFeedback_PriorityId",
                table: "JiraFeedback",
                column: "PriorityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JiraFeedback");

            migrationBuilder.DropTable(
                name: "Browsers");

            migrationBuilder.DropTable(
                name: "IssueTypes");

            migrationBuilder.DeleteData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<int>(
                name: "JiraId",
                table: "Severity",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Browser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    JiraId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Browser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IssueType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    JiraId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueType", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Browser",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, 1, "Chrome" },
                    { 2, true, 2, "Safari" },
                    { 3, true, 3, "Edge" },
                    { 4, true, 4, "Firefox" },
                    { 5, true, 5, "Opera" },
                    { 6, true, 6, "Other" }
                });

            migrationBuilder.InsertData(
                table: "IssueType",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, 1, "Report a Bug" },
                    { 2, true, 114, "Submit a Complaint" },
                    { 3, true, 2, "Suggest an improvement" },
                    { 4, true, 3, "Other" }
                });

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "JiraId", "Name" },
                values: new object[] { 1, "Critical" });

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 2,
                column: "JiraId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 3,
                column: "JiraId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Severity",
                keyColumn: "Id",
                keyValue: 4,
                column: "JiraId",
                value: 4);
        }
    }
}
