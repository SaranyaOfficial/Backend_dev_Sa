using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ModificationsInPartNumberMappings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryMappings_InventoryPartNumbers_PartNumberId",
                table: "InventoryMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltSeries_InventoryPartNumbers_PartNumberId",
                table: "QuiltSeries");

            migrationBuilder.DropTable(
                name: "InventoryPartNumbers");

            migrationBuilder.RenameColumn(
                name: "PartNumberId",
                table: "QuiltSeries",
                newName: "InventoryMappingsId");

            migrationBuilder.RenameIndex(
                name: "IX_QuiltSeries_PartNumberId",
                table: "QuiltSeries",
                newName: "IX_QuiltSeries_InventoryMappingsId");

            migrationBuilder.RenameColumn(
                name: "PartNumberId",
                table: "InventoryMappings",
                newName: "QuiltDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryMappings_PartNumberId",
                table: "InventoryMappings",
                newName: "IX_InventoryMappings_QuiltDefinitionId");

            migrationBuilder.AddColumn<string>(
                name: "PartNumber",
                table: "InventoryMappings",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMappings_PartNumber",
                table: "InventoryMappings",
                column: "PartNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryMappings_QuiltDefinition_QuiltDefinitionId",
                table: "InventoryMappings",
                column: "QuiltDefinitionId",
                principalTable: "QuiltDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltSeries_InventoryMappings_InventoryMappingsId",
                table: "QuiltSeries",
                column: "InventoryMappingsId",
                principalTable: "InventoryMappings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryMappings_QuiltDefinition_QuiltDefinitionId",
                table: "InventoryMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltSeries_InventoryMappings_InventoryMappingsId",
                table: "QuiltSeries");

            migrationBuilder.DropIndex(
                name: "IX_InventoryMappings_PartNumber",
                table: "InventoryMappings");

            migrationBuilder.DropColumn(
                name: "PartNumber",
                table: "InventoryMappings");

            migrationBuilder.RenameColumn(
                name: "InventoryMappingsId",
                table: "QuiltSeries",
                newName: "PartNumberId");

            migrationBuilder.RenameIndex(
                name: "IX_QuiltSeries_InventoryMappingsId",
                table: "QuiltSeries",
                newName: "IX_QuiltSeries_PartNumberId");

            migrationBuilder.RenameColumn(
                name: "QuiltDefinitionId",
                table: "InventoryMappings",
                newName: "PartNumberId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryMappings_QuiltDefinitionId",
                table: "InventoryMappings",
                newName: "IX_InventoryMappings_PartNumberId");

            migrationBuilder.CreateTable(
                name: "InventoryPartNumbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryPartNumbers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryPartNumbers_PartNumber",
                table: "InventoryPartNumbers",
                column: "PartNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryMappings_InventoryPartNumbers_PartNumberId",
                table: "InventoryMappings",
                column: "PartNumberId",
                principalTable: "InventoryPartNumbers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltSeries_InventoryPartNumbers_PartNumberId",
                table: "QuiltSeries",
                column: "PartNumberId",
                principalTable: "InventoryPartNumbers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
