using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class LocationThresholds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocationThreshold",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    QuiltTypeId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    ThresholdValue = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationThreshold", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationThreshold_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationThreshold_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationThreshold_QuiltTypes_QuiltTypeId",
                        column: x => x.QuiltTypeId,
                        principalTable: "QuiltTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LocationThreshold_CustomerId",
                table: "LocationThreshold",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationThreshold_LocationId",
                table: "LocationThreshold",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationThreshold_QuiltTypeId",
                table: "LocationThreshold",
                column: "QuiltTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationThreshold");
        }
    }
}
