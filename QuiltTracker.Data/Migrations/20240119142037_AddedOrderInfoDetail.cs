using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedOrderInfoDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderInfoId",
                table: "QuiltMappings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConsignedCustomer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ConsignedLocationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsignedCustomer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderInfoDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderInfoId = table.Column<int>(type: "int", nullable: false),
                    QuiltsAssigned = table.Column<int>(type: "int", nullable: false),
                    AssignedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderInfoDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderInfoDetail_OrderInfo_OrderInfoId",
                        column: x => x.OrderInfoId,
                        principalTable: "OrderInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuiltMappings_OrderInfoId",
                table: "QuiltMappings",
                column: "OrderInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderInfoDetail_OrderInfoId",
                table: "OrderInfoDetail",
                column: "OrderInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoId",
                table: "QuiltMappings",
                column: "OrderInfoId",
                principalTable: "OrderInfoDetail",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltMappings_OrderInfoDetail_OrderInfoId",
                table: "QuiltMappings");

            migrationBuilder.DropTable(
                name: "ConsignedCustomer");

            migrationBuilder.DropTable(
                name: "OrderInfoDetail");

            migrationBuilder.DropIndex(
                name: "IX_QuiltMappings_OrderInfoId",
                table: "QuiltMappings");

            migrationBuilder.DropColumn(
                name: "OrderInfoId",
                table: "QuiltMappings");
        }
    }
}
