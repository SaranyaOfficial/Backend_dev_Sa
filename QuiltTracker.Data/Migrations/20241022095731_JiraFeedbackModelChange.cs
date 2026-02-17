using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class JiraFeedbackModelChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppMode",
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
                    table.PrimaryKey("PK_AppMode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobilePlatform",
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
                    table.PrimaryKey("PK_MobilePlatform", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AppMode",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, "10506", "Web" },
                    { 2, true, "10539", "Mobile" }
                });

            migrationBuilder.InsertData(
                table: "MobilePlatform",
                columns: new[] { "Id", "Active", "JiraId", "Name" },
                values: new object[,]
                {
                    { 1, true, "10507", "Android" },
                    { 2, true, "10508", "IOS" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppMode");

            migrationBuilder.DropTable(
                name: "MobilePlatform");
        }
    }
}
