using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddThirdPartyBillingInOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyBillings_Customers_CustomerId",
                table: "ThirdPartyBillings");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "ThirdPartyBillings",
                newName: "OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyBillings_CustomerId",
                table: "ThirdPartyBillings",
                newName: "IX_ThirdPartyBillings_OrderId");

            migrationBuilder.CreateTable(
                name: "LocationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationType", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LocationType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "QO" });

            migrationBuilder.InsertData(
                table: "LocationType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 2, "DC" });

            migrationBuilder.InsertData(
                table: "LocationType",
                columns: new[] { "Id", "Name" },
                values: new object[] { 3, "CO" });

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyBillings_Orders_OrderId",
                table: "ThirdPartyBillings",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyBillings_Orders_OrderId",
                table: "ThirdPartyBillings");

            migrationBuilder.DropTable(
                name: "LocationType");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "ThirdPartyBillings",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyBillings_OrderId",
                table: "ThirdPartyBillings",
                newName: "IX_ThirdPartyBillings_CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyBillings_Customers_CustomerId",
                table: "ThirdPartyBillings",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
