using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class CustomerCustGroupMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustGroupId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustGroupId",
                table: "Customers",
                column: "CustGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_CustGroups_CustGroupId",
                table: "Customers",
                column: "CustGroupId",
                principalTable: "CustGroups",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_CustGroups_CustGroupId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_CustGroupId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CustGroupId",
                table: "Customers");
        }
    }
}
