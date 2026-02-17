 using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RepairTypes",
                columns: table => new
                {
                    RepairTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DefaultStatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairTypes", x => x.RepairTypeId);
                });

            migrationBuilder.CreateTable(
                name: "PalletRepairType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PalletId = table.Column<int>(type: "int", nullable: false),
                    RepairTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PalletRepairType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PalletRepairType_Pallets_PalletId",
                        column: x => x.PalletId,
                        principalTable: "Pallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PalletRepairType_RepairTypes_RepairTypeId",
                        column: x => x.RepairTypeId,
                        principalTable: "RepairTypes",
                        principalColumn: "RepairTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuiltRepairType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuiltId = table.Column<int>(type: "int", nullable: false),
                    RepairTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltRepairType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltRepairType_Quilts_QuiltId",
                        column: x => x.QuiltId,
                        principalTable: "Quilts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuiltRepairType_RepairTypes_RepairTypeId",
                        column: x => x.RepairTypeId,
                        principalTable: "RepairTypes",
                        principalColumn: "RepairTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuiltRepairTypeHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuiltHistoryId = table.Column<int>(type: "int", nullable: false),
                    RepairTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltRepairTypeHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltRepairTypeHistory_QuiltHistory_QuiltHistoryId",
                        column: x => x.QuiltHistoryId,
                        principalTable: "QuiltHistory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuiltRepairTypeHistory_RepairTypes_RepairTypeId",
                        column: x => x.RepairTypeId,
                        principalTable: "RepairTypes",
                        principalColumn: "RepairTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "RepairTypes",
                columns: new[] { "RepairTypeId", "DefaultStatusId", "IsActive", "RepairTypeName" },
                values: new object[,]
                {
                    { 1, 9, true, "Repair by using tape (small holes)" },
                    { 2, 9, true, "Repair by adding some stitches (skip stitches)" },
                    { 3, 9, true, "No label" },
                    { 4, 7, true, "Hole" },
                    { 5, 7, true, "Ink" },
                    { 6, 7, true, "Dirty" },
                    { 7, 7, true, "Torn" },
                    { 8, 6, true, "Repair by peeling off adhesive tape" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PalletRepairType_PalletId",
                table: "PalletRepairType",
                column: "PalletId");

            migrationBuilder.CreateIndex(
                name: "IX_PalletRepairType_RepairTypeId",
                table: "PalletRepairType",
                column: "RepairTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltRepairType_QuiltId",
                table: "QuiltRepairType",
                column: "QuiltId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltRepairType_RepairTypeId",
                table: "QuiltRepairType",
                column: "RepairTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltRepairTypeHistory_QuiltHistoryId",
                table: "QuiltRepairTypeHistory",
                column: "QuiltHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltRepairTypeHistory_RepairTypeId",
                table: "QuiltRepairTypeHistory",
                column: "RepairTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PalletRepairType");

            migrationBuilder.DropTable(
                name: "QuiltRepairType");

            migrationBuilder.DropTable(
                name: "QuiltRepairTypeHistory");

            migrationBuilder.DropTable(
                name: "RepairTypes");
        }
    }
}
