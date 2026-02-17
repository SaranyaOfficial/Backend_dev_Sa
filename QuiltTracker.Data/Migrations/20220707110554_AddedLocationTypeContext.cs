using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedLocationTypeContext : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_LocationType_LocationTypeId",
                table: "Locations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationType",
                table: "LocationType");

            migrationBuilder.RenameTable(
                name: "LocationType",
                newName: "LocationTypes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationTypes",
                table: "LocationTypes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                table: "Locations",
                column: "LocationTypeId",
                principalTable: "LocationTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                table: "Locations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationTypes",
                table: "LocationTypes");

            migrationBuilder.RenameTable(
                name: "LocationTypes",
                newName: "LocationType");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationType",
                table: "LocationType",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_LocationType_LocationTypeId",
                table: "Locations",
                column: "LocationTypeId",
                principalTable: "LocationType",
                principalColumn: "Id");
        }
    }
}
