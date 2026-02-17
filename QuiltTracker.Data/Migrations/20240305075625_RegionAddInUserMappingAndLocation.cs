using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class RegionAddInUserMappingAndLocation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_Customers_CustomerId",
                table: "UserMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProperties_Company_RegionId",
                table: "UserProperties");

            migrationBuilder.DropIndex(
                name: "IX_UserProperties_RegionId",
                table: "UserProperties");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "UserProperties");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "UserMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "UserMappings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserMappings_RegionId",
                table: "UserMappings",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_RegionId",
                table: "Locations",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Company_RegionId",
                table: "Locations",
                column: "RegionId",
                principalTable: "Company",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_Company_RegionId",
                table: "UserMappings",
                column: "RegionId",
                principalTable: "Company",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_Customers_CustomerId",
                table: "UserMappings",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Company_RegionId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_Company_RegionId",
                table: "UserMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_Customers_CustomerId",
                table: "UserMappings");

            migrationBuilder.DropIndex(
                name: "IX_UserMappings_RegionId",
                table: "UserMappings");

            migrationBuilder.DropIndex(
                name: "IX_Locations_RegionId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "UserMappings");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "Locations");

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "UserProperties",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "UserMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProperties_RegionId",
                table: "UserProperties",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_Customers_CustomerId",
                table: "UserMappings",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProperties_Company_RegionId",
                table: "UserProperties",
                column: "RegionId",
                principalTable: "Company",
                principalColumn: "Id");
        }
    }
}
