using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class JiraTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Browser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JiraId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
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
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JiraId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Severity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JiraId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Severity", x => x.Id);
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

            migrationBuilder.InsertData(
                table: "Severity",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, 1, "Critical" },
                    { 2, true, 2, "High" },
                    { 3, true, 3, "Medium" },
                    { 4, true, 4, "Low" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Browser");

            migrationBuilder.DropTable(
                name: "IssueType");

            migrationBuilder.DropTable(
                name: "Severity");
        }
    }
}
