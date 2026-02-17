using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class CustomerInventoryHistoryChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxQuilts",
                table: "InventoryMappings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MovementType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerInventoryHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    QuiltId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MovementTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerInventoryHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerInventoryHistory_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerInventoryHistory_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerInventoryHistory_MovementType_MovementTypeId",
                        column: x => x.MovementTypeId,
                        principalTable: "MovementType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerInventoryHistory_Quilts_QuiltId",
                        column: x => x.QuiltId,
                        principalTable: "Quilts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MovementType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Inbound" });

            migrationBuilder.InsertData(
                table: "MovementType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 2, "Outbound" });

            migrationBuilder.InsertData(
                table: "MovementType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 3, "Onhand" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInventoryHistory_CustomerId",
                table: "CustomerInventoryHistory",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInventoryHistory_LocationId",
                table: "CustomerInventoryHistory",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInventoryHistory_MovementTypeId",
                table: "CustomerInventoryHistory",
                column: "MovementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInventoryHistory_QuiltId",
                table: "CustomerInventoryHistory",
                column: "QuiltId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerInventoryHistory");

            migrationBuilder.DropTable(
                name: "MovementType");

            migrationBuilder.DropColumn(
                name: "MaxQuilts",
                table: "InventoryMappings");
        }
    }
}
