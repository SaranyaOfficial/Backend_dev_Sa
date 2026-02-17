using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedCustomerFieldsInCustGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "CustGroups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustNum",
                table: "CustGroups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerNumber",
                table: "CustGroups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsFreightForwarder",
                table: "CustGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "CustGroups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "SpecialCustomer",
                table: "CustGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_CustGroups_CityId",
                table: "CustGroups",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustGroups_Cities_CityId",
                table: "CustGroups",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustGroups_Cities_CityId",
                table: "CustGroups");

            migrationBuilder.DropIndex(
                name: "IX_CustGroups_CityId",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "CustNum",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "CustomerNumber",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "IsFreightForwarder",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "SpecialCustomer",
                table: "CustGroups");
        }
    }
}
