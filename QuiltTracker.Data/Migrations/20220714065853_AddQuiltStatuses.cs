using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddQuiltStatuses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuiltStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltStatuses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "QuiltStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[,]
                {
                    { 1, "Received" },
                    { 2, "Shipped" },
                    { 3, "Ready to Ship" },
                    { 4, "On Hand" },
                    { 5, "Inspect" },
                    { 6, "Cleaning" },
                    { 7, "Retired" },
                    { 8, "Damaged" },
                    { 9, "Repairing" },
                    { 10, "Lost" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuiltStatuses");
        }
    }
}
