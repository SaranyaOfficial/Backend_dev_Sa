using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedQuiltMovementHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuiltMovementHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    QuiltTypeId = table.Column<int>(type: "int", nullable: false),
                    Onhand = table.Column<int>(type: "int", nullable: false),
                    Inbound = table.Column<int>(type: "int", nullable: false),
                    Outbound = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltMovementHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltMovementHistories_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuiltMovementHistories_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuiltMovementHistories_QuiltTypes_QuiltTypeId",
                        column: x => x.QuiltTypeId,
                        principalTable: "QuiltTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuiltMovementHistories_CustomerId",
                table: "QuiltMovementHistories",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltMovementHistories_LocationId",
                table: "QuiltMovementHistories",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltMovementHistories_QuiltTypeId",
                table: "QuiltMovementHistories",
                column: "QuiltTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuiltMovementHistories");
        }
    }
}
