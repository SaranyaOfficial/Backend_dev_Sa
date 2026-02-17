using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class QRRelatedTableModificaions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuiltSeriesId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuiltSeriesDocumentMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuiltSeriesId = table.Column<int>(type: "int", nullable: false),
                    DocumentPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltSeriesDocumentMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltSeriesDocumentMappings_QuiltSeries_QuiltSeriesId",
                        column: x => x.QuiltSeriesId,
                        principalTable: "QuiltSeries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_QuiltSeriesId",
                table: "Quilts",
                column: "QuiltSeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltSeriesDocumentMappings_QuiltSeriesId",
                table: "QuiltSeriesDocumentMappings",
                column: "QuiltSeriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quilts_QuiltSeries_QuiltSeriesId",
                table: "Quilts",
                column: "QuiltSeriesId",
                principalTable: "QuiltSeries",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quilts_QuiltSeries_QuiltSeriesId",
                table: "Quilts");

            migrationBuilder.DropTable(
                name: "QuiltSeriesDocumentMappings");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_QuiltSeriesId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "QuiltSeriesId",
                table: "Quilts");
        }
    }
}
