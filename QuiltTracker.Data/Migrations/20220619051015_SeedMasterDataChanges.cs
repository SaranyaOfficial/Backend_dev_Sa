using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class SeedMasterDataChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltSize",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltSize",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltDefinition",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltDefinition",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltConstruction",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltConstruction",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "FAQ",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "FAQ",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Cities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "OrderStatus",
                columns: new[] { "Id", "Status" },
                values: new object[,]
                {
                    { 1, "Open" },
                    { 2, "Partially Shipped" },
                    { 3, "Active" },
                    { 4, "Closed" }
                });

            migrationBuilder.InsertData(
                table: "OrderType",
                columns: new[] { "Id", "Type" },
                values: new object[,]
                {
                    { 1, "Leased" },
                    { 2, "Purchased" }
                });

            migrationBuilder.InsertData(
                table: "QuiltConstruction",
                columns: new[] { "Id", "Active", "Construction", "CreatedBy", "CreatedDate", "Type", "UpdatedBy", "UpdatedDate", "isDeleted" },
                values: new object[,]
                {
                    { 1, true, "Standard", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Q", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 2, true, "Breathable", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "B", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 3, true, "White Skin", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "W", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 4, true, "Grey Typar", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "G", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 5, true, "Reflective", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "R", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 6, true, "Perforated", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "A", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 7, true, "Ballistic 1680", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "P", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 8, true, "Kit versions of any product", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "K", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 9, true, "Master Box", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "B", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false }
                });

            migrationBuilder.InsertData(
                table: "QuiltDefinition",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "Description", "MaxPallet", "PartNumber", "Type", "UpdatedBy", "UpdatedDate", "isDeleted" },
                values: new object[,]
                {
                    { 1, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Cargo", 30, "6900", "C", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 2, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Drum", 30, "6900", "D", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 3, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Foil", 30, "6916", "F", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 4, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Kit", 30, "6900", "K", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 5, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Pallet", 30, "6900", "P", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 6, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Pallet Q", 30, "6902", "Q", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 7, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Cover", 30, "6902", "S", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 8, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Tharma Pak", 30, "6901", "T", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 9, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Tote", 30, "6900", "O", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 10, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "ULD", 30, "6902", "U", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 11, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Cap & Wrap", 30, "6900", "W", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 12, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Master Box", 30, "0000", "M", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false }
                });

            migrationBuilder.InsertData(
                table: "QuiltSize",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "Size", "Type", "UpdatedBy", "UpdatedDate", "isDeleted" },
                values: new object[,]
                {
                    { 1, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "2 tub", "02", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 2, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "4 tub", "05", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 3, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "15\" tall", "15", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 4, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "24\" tall", "24", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 5, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "26\" tall", "26", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 6, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "36\" tall", "36", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 7, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "50\" tall", "50", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 8, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "54\" tall", "54", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 9, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "60\" tall", "60", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 10, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "64\" tall", "64", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 11, true, null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "72\" tall", "72", null, new DateTime(2022, 6, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), false }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateId",
                table: "Cities",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities",
                column: "StateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities");

            migrationBuilder.DropIndex(
                name: "IX_Cities_StateId",
                table: "Cities");

            migrationBuilder.DeleteData(
                table: "OrderStatus",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderStatus",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderStatus",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderStatus",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "QuiltConstruction",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "QuiltDefinition",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "QuiltSize",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "Cities");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltSize",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltSize",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltDefinition",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltDefinition",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "QuiltConstruction",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuiltConstruction",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "FAQ",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "FAQ",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
