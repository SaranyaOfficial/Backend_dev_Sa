using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class CustomerTypeChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RetiredStatusId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerFacingDescription",
                table: "InventoryMappings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CustomerTypeId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustomerType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerType", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CustomerType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Purchased" },
                    { 2, "Leased" },
                    { 3, "Both" }
                });

            migrationBuilder.InsertData(
                table: "QuiltStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[] { 13, "Repurposed" });

            migrationBuilder.CreateIndex(
                name: "IX_Quilts_RetiredStatusId",
                table: "Quilts",
                column: "RetiredStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerTypeId",
                table: "Customers",
                column: "CustomerTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_CustomerType_CustomerTypeId",
                table: "Customers",
                column: "CustomerTypeId",
                principalTable: "CustomerType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Quilts_QuiltStatuses_RetiredStatusId",
                table: "Quilts",
                column: "RetiredStatusId",
                principalTable: "QuiltStatuses",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_CustomerType_CustomerTypeId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Quilts_QuiltStatuses_RetiredStatusId",
                table: "Quilts");

            migrationBuilder.DropTable(
                name: "CustomerType");

            migrationBuilder.DropIndex(
                name: "IX_Quilts_RetiredStatusId",
                table: "Quilts");

            migrationBuilder.DropIndex(
                name: "IX_Customers_CustomerTypeId",
                table: "Customers");

            migrationBuilder.DeleteData(
                table: "QuiltStatuses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DropColumn(
                name: "RetiredStatusId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "CustomerFacingDescription",
                table: "InventoryMappings");

            migrationBuilder.DropColumn(
                name: "CustomerTypeId",
                table: "Customers");
        }
    }
}
