using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedEmailAndInactivePAlletStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Email",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Receiver = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailSentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsMailSent = table.Column<bool>(type: "bit", nullable: false),
                    EmailScenarioId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Email", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Email_EmailScenarios_EmailScenarioId",
                        column: x => x.EmailScenarioId,
                        principalTable: "EmailScenarios",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "PalletStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[] { 11, "Inactive" });

            migrationBuilder.CreateIndex(
                name: "IX_Email_EmailScenarioId",
                table: "Email",
                column: "EmailScenarioId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Email");

            migrationBuilder.DeleteData(
                table: "PalletStatuses",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
