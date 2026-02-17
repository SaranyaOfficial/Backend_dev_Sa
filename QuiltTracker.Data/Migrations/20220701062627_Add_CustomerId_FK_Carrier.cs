using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class Add_CustomerId_FK_Carrier : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Carriers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_CustomerId",
                table: "Carriers",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carriers_Customers_CustomerId",
                table: "Carriers",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carriers_Customers_CustomerId",
                table: "Carriers");

            migrationBuilder.DropIndex(
                name: "IX_Carriers_CustomerId",
                table: "Carriers");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Carriers");
        }
    }
}
