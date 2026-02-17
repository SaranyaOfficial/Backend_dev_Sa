using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class thresholdtablechange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationThreshold_Customers_CustomerId",
                table: "LocationThreshold");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationThreshold_QuiltTypes_QuiltTypeId",
                table: "LocationThreshold");

            migrationBuilder.DropIndex(
                name: "IX_LocationThreshold_CustomerId",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "LocationThreshold");

            migrationBuilder.RenameColumn(
                name: "QuiltTypeId",
                table: "LocationThreshold",
                newName: "InventoryId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationThreshold_QuiltTypeId",
                table: "LocationThreshold",
                newName: "IX_LocationThreshold_InventoryId");

            migrationBuilder.AlterColumn<int>(
                name: "ThresholdValue",
                table: "LocationThreshold",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "LocationThreshold",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "LocationThreshold",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "LocationThreshold",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PartNumber",
                table: "LocationThreshold",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "LocationThreshold",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "LocationThreshold",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "LocationThreshold",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "LocationThreshold",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_InventoryId",
                table: "LocationThreshold",
                column: "InventoryId",
                principalTable: "InventoryMappings",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationThreshold_InventoryMappings_InventoryId",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "PartNumber",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "LocationThreshold");

            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "LocationThreshold");

            migrationBuilder.RenameColumn(
                name: "InventoryId",
                table: "LocationThreshold",
                newName: "QuiltTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LocationThreshold_InventoryId",
                table: "LocationThreshold",
                newName: "IX_LocationThreshold_QuiltTypeId");

            migrationBuilder.AlterColumn<long>(
                name: "ThresholdValue",
                table: "LocationThreshold",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "LocationThreshold",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LocationThreshold_CustomerId",
                table: "LocationThreshold",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationThreshold_Customers_CustomerId",
                table: "LocationThreshold",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationThreshold_QuiltTypes_QuiltTypeId",
                table: "LocationThreshold",
                column: "QuiltTypeId",
                principalTable: "QuiltTypes",
                principalColumn: "Id");
        }
    }
}
