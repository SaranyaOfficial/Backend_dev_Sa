using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangesForGlobalCustomerAdminRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustGroupId",
                table: "UserMappings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustGroupId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustGroups", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserMappings_CustGroupId",
                table: "UserMappings",
                column: "CustGroupId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_UserMappings_CustGroups_CustGroupId",
                table: "UserMappings",
                column: "CustGroupId",
                principalTable: "CustGroups",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_CustGroups_CustGroupId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserMappings_CustGroups_CustGroupId",
                table: "UserMappings");

            migrationBuilder.DropTable(
                name: "CustGroups");

            migrationBuilder.DropIndex(
                name: "IX_UserMappings_CustGroupId",
                table: "UserMappings");

            migrationBuilder.DropIndex(
                name: "IX_Customers_CustGroupId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CustGroupId",
                table: "UserMappings");

            migrationBuilder.DropColumn(
                name: "CustGroupId",
                table: "Customers");
        }
    }
}
