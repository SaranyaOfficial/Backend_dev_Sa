using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class ChangesInPalletAndQuiltMappings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "QuiltMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "QuiltMappings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "QuiltMappings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "QuiltStatusId",
                table: "QuiltMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "QuiltMappings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "QuiltMappings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "QuiltMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "PalletMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "PalletMappings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PalletMappings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PalletStatusId",
                table: "PalletMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "PalletMappings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "PalletMappings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "PalletMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "QuiltStatusId",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "PalletStatusId",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "PalletMappings");

            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "PalletMappings");
        }
    }
}
