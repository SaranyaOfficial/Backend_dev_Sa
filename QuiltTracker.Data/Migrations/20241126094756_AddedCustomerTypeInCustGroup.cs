using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedCustomerTypeInCustGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerTypeId",
                table: "CustGroups",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustGroups_CustomerTypeId",
                table: "CustGroups",
                column: "CustomerTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustGroups_CustomerType_CustomerTypeId",
                table: "CustGroups",
                column: "CustomerTypeId",
                principalTable: "CustomerType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustGroups_CustomerType_CustomerTypeId",
                table: "CustGroups");

            migrationBuilder.DropIndex(
                name: "IX_CustGroups_CustomerTypeId",
                table: "CustGroups");

            migrationBuilder.DropColumn(
                name: "CustomerTypeId",
                table: "CustGroups");
        }
    }
}
