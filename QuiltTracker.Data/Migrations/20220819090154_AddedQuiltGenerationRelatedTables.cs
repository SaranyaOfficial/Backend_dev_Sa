using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedQuiltGenerationRelatedTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryPartNumbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryPartNumbers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartNumberId = table.Column<int>(type: "int", nullable: false),
                    QuiltTypeId = table.Column<int>(type: "int", nullable: false),
                    QuiltConstructionId = table.Column<int>(type: "int", nullable: false),
                    QuiltSizeId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryMappings_InventoryPartNumbers_PartNumberId",
                        column: x => x.PartNumberId,
                        principalTable: "InventoryPartNumbers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryMappings_QuiltConstruction_QuiltConstructionId",
                        column: x => x.QuiltConstructionId,
                        principalTable: "QuiltConstruction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryMappings_QuiltSize_QuiltSizeId",
                        column: x => x.QuiltSizeId,
                        principalTable: "QuiltSize",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryMappings_QuiltTypes_QuiltTypeId",
                        column: x => x.QuiltTypeId,
                        principalTable: "QuiltTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuiltSeries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartNumberId = table.Column<int>(type: "int", nullable: false),
                    QuiltSeriesStart = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuiltSeriesEnd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltSeries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltSeries_InventoryPartNumbers_PartNumberId",
                        column: x => x.PartNumberId,
                        principalTable: "InventoryPartNumbers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMappings_PartNumberId",
                table: "InventoryMappings",
                column: "PartNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMappings_QuiltConstructionId",
                table: "InventoryMappings",
                column: "QuiltConstructionId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMappings_QuiltSizeId",
                table: "InventoryMappings",
                column: "QuiltSizeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMappings_QuiltTypeId",
                table: "InventoryMappings",
                column: "QuiltTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryPartNumbers_PartNumber",
                table: "InventoryPartNumbers",
                column: "PartNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuiltSeries_PartNumberId",
                table: "QuiltSeries",
                column: "PartNumberId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryMappings");

            migrationBuilder.DropTable(
                name: "QuiltSeries");

            migrationBuilder.DropTable(
                name: "InventoryPartNumbers");
        }
    }
}
