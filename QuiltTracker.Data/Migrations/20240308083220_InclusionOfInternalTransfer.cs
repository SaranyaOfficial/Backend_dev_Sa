using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class InclusionOfInternalTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ShipmentTypes",
                columns: new[] { "Id", "Type" },
                values: new object[] { 4, "Internal Transfer" });

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 33,
                column: "ShipmentTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 37,
                column: "ShipmentTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 39,
                column: "ShipmentTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 40,
                column: "ShipmentTypeId",
                value: 4);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShipmentTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 33,
                column: "ShipmentTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 37,
                column: "ShipmentTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 39,
                column: "ShipmentTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 40,
                column: "ShipmentTypeId",
                value: 3);
        }
    }
}
