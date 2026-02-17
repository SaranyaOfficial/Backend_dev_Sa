using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddQuiltsAndPalletsTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1833);

            migrationBuilder.CreateTable(
                name: "Pallets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuiltStatusId = table.Column<int>(type: "int", nullable: true),
                    TotalQuilts = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pallets_QuiltStatuses_QuiltStatusId",
                        column: x => x.QuiltStatusId,
                        principalTable: "QuiltStatuses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Quilts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuiltTypeId = table.Column<int>(type: "int", nullable: true),
                    QuiltStatusId = table.Column<int>(type: "int", nullable: true),
                    PalletId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quilts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quilts_Pallets_PalletId",
                        column: x => x.PalletId,
                        principalTable: "Pallets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quilts_QuiltStatuses_QuiltStatusId",
                        column: x => x.QuiltStatusId,
                        principalTable: "QuiltStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quilts_QuiltTypes_QuiltTypeId",
                        column: x => x.QuiltTypeId,
                        principalTable: "QuiltTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1472,
                column: "CountryId",
                value: 48);

            migrationBuilder.CreateIndex(
                name: "IX_Pallets_QuiltStatusId",
                table: "Pallets",
                column: "QuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_PalletId",
                table: "Quilts",
                column: "PalletId");

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_QuiltStatusId",
                table: "Quilts",
                column: "QuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_QuiltTypeId",
                table: "Quilts",
                column: "QuiltTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Quilts");

            migrationBuilder.DropTable(
                name: "Pallets");

            migrationBuilder.UpdateData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1472,
                column: "CountryId",
                value: 42);

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[] { 1833, 48, "Nakhon Ratchasima" });
        }
    }
}
