using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class DocumentChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentPath",
                table: "QuiltSeriesDocumentMappings");

            migrationBuilder.RenameColumn(
                name: "DocumentType",
                table: "QuiltSeriesDocumentMappings",
                newName: "DocumentId");

            migrationBuilder.CreateTable(
                name: "Document",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentExtension = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentSize = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Document", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuiltSeriesDocumentMappings_DocumentId",
                table: "QuiltSeriesDocumentMappings",
                column: "DocumentId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltSeriesDocumentMappings_Document_DocumentId",
                table: "QuiltSeriesDocumentMappings",
                column: "DocumentId",
                principalTable: "Document",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltSeriesDocumentMappings_Document_DocumentId",
                table: "QuiltSeriesDocumentMappings");

            migrationBuilder.DropTable(
                name: "Document");

            migrationBuilder.DropIndex(
                name: "IX_QuiltSeriesDocumentMappings_DocumentId",
                table: "QuiltSeriesDocumentMappings");

            migrationBuilder.RenameColumn(
                name: "DocumentId",
                table: "QuiltSeriesDocumentMappings",
                newName: "DocumentType");

            migrationBuilder.AddColumn<string>(
                name: "DocumentPath",
                table: "QuiltSeriesDocumentMappings",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
