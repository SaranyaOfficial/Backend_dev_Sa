using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangingWareHouseToServiceCenter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 10,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 11,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 12,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 13,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 15,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 16,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 17,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 18,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 20,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 21,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 22,
                column: "ToLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 23,
                column: "ToLocationTypeId",
                value: 4);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 10,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 11,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 12,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 13,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 15,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 16,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 17,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 18,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 20,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 21,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 22,
                column: "ToLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ShipmentConfiguration",
                keyColumn: "Id",
                keyValue: 23,
                column: "ToLocationTypeId",
                value: 1);
        }
    }
}
