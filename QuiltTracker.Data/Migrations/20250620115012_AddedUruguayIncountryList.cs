using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedUruguayIncountryList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_QuiltLocations_Orders_OrderId",
            //    table: "QuiltLocations");

            //migrationBuilder.AddColumn<int>(
            //    name: "OrderNickNameId",
            //    table: "Orders",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "OrderNickName",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CustomerId = table.Column<int>(type: "int", nullable: false),
            //        NickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        isDeleted = table.Column<bool>(type: "bit", nullable: false),
            //        Active = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_OrderNickName", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_OrderNickName_Customers_CustomerId",
            //            column: x => x.CustomerId,
            //            principalTable: "Customers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Name" },
                values: new object[] { 57, "Uruguay" });

            migrationBuilder.InsertData(
                table: "CountryContinentMapping",
                columns: new[] { "Id", "ContinentId", "CountryId" },
                values: new object[] { 57, 4, 57 });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1891, 57, "Artigas" },
                    { 1892, 57, "Canelones" },
                    { 1893, 57, "Cerro Largo" },
                    { 1894, 57, "Colonia" },
                    { 1895, 57, "Durazno" },
                    { 1896, 57, "Flores" },
                    { 1897, 57, "Florida" },
                    { 1898, 57, "Lavalleja" },
                    { 1899, 57, "Maldonado" },
                    { 1900, 57, "Montevideo" },
                    { 1901, 57, "Paysandú" },
                    { 1902, 57, "Río Negro" },
                    { 1903, 57, "Rivera" },
                    { 1904, 57, "Rocha" },
                    { 1905, 57, "Salto" },
                    { 1906, 57, "San José" },
                    { 1907, 57, "Soriano" },
                    { 1908, 57, "Tacuarembó" },
                    { 1909, 57, "Treinta y Tres" }
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_Orders_OrderNickNameId",
            //    table: "Orders",
            //    column: "OrderNickNameId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OrderNickName_CustomerId",
            //    table: "OrderNickName",
            //    column: "CustomerId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Orders_OrderNickName_OrderNickNameId",
            //    table: "Orders",
            //    column: "OrderNickNameId",
            //    principalTable: "OrderNickName",
            //    principalColumn: "Id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_QuiltLocations_Orders_OrderId",
            //    table: "QuiltLocations",
            //    column: "OrderId",
            //    principalTable: "Orders",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_Orders_OrderNickName_OrderNickNameId",
            //    table: "Orders");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_QuiltLocations_Orders_OrderId",
            //    table: "QuiltLocations");

            //migrationBuilder.DropTable(
            //    name: "OrderNickName");

            //migrationBuilder.DropIndex(
            //    name: "IX_Orders_OrderNickNameId",
            //    table: "Orders");

            migrationBuilder.DeleteData(
                table: "CountryContinentMapping",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1891);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1892);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1893);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1894);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1895);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1896);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1897);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1898);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1899);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1900);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1901);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1902);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1903);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1904);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1905);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1906);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1907);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1908);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1909);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 57);

            //migrationBuilder.DropColumn(
            //    name: "OrderNickNameId",
            //    table: "Orders");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_QuiltLocations_Orders_OrderId",
            //    table: "QuiltLocations",
            //    column: "OrderId",
            //    principalTable: "Orders",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
