using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ReportRolesAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReportRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportRoles_ReportTypes_ReportId",
                        column: x => x.ReportId,
                        principalTable: "ReportTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[,]
                {
                    { 1, true, 1, 2 },
                    { 2, true, 3, 2 },
                    { 3, true, 5, 2 },
                    { 4, true, 2, 3 },
                    { 5, true, 3, 3 },
                    { 6, true, 5, 3 },
                    { 7, true, 6, 3 },
                    { 8, true, 7, 3 },
                    { 9, true, 8, 3 },
                    { 10, true, 5, 4 },
                    { 11, true, 6, 4 },
                    { 12, true, 7, 4 },
                    { 13, true, 8, 4 },
                    { 14, true, 1, 1 },
                    { 15, true, 2, 1 },
                    { 16, true, 3, 1 },
                    { 17, true, 4, 1 },
                    { 18, true, 5, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportRoles_ReportId",
                table: "ReportRoles",
                column: "ReportId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportRoles");
        }
    }
}
