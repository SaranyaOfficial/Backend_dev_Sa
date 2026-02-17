using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangesForCustGroupsANdFreightForwarder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<bool>(
                name: "IsFreightForwarder",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCustom",
                table: "CustGroups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CustomerGroupMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CustGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerGroupMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerGroupMappings_CustGroups_CustGroupId",
                        column: x => x.CustGroupId,
                        principalTable: "CustGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerGroupMappings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerGroupMappings_CustGroupId",
                table: "CustomerGroupMappings",
                column: "CustGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerGroupMappings_CustomerId",
                table: "CustomerGroupMappings",
                column: "CustomerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerGroupMappings");

            migrationBuilder.DropColumn(
                name: "IsFreightForwarder",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "IsCustom",
                table: "CustGroups");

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
    }
}
