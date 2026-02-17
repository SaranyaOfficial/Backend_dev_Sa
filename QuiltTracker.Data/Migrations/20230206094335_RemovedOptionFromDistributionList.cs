using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RemovedOptionFromDistributionList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_Locations_LocationId",
                table: "UserMappings");

            migrationBuilder.DeleteData(
                table: "EmailScenarios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "UserMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_Locations_LocationId",
                table: "UserMappings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_Locations_LocationId",
                table: "UserMappings");

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "UserMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "EmailScenarios",
                columns: new[] { "Id", "Name" },
                values: new object[] { 5, "Wrong Quilt Delivery - Location" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_Locations_LocationId",
                table: "UserMappings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }
    }
}
