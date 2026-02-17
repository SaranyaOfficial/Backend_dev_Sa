using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedPalletStatusAndMasterQuiltType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pallets_QuiltStatuses_QuiltStatusId",
                table: "Pallets");

            migrationBuilder.RenameColumn(
                name: "QuiltStatusId",
                table: "Pallets",
                newName: "PalletStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Pallets_QuiltStatusId",
                table: "Pallets",
                newName: "IX_Pallets_PalletStatusId");

            migrationBuilder.AddColumn<int>(
                name: "MasterQuiltTypeId",
                table: "QuiltTypes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MasterQuiltTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterQuiltTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PalletStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PalletStatuses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MasterQuiltTypes",
                columns: new[] { "Id", "Type" },
                values: new object[,]
                {
                    { 1, "CQ" },
                    { 2, "BQ" },
                    { 3, "PQ" },
                    { 4, "TP" }
                });

            migrationBuilder.InsertData(
                table: "PalletStatuses",
                columns: new[] { "Id", "Status" },
                values: new object[,]
                {
                    { 1, "Received" },
                    { 2, "Shipped" },
                    { 3, "Ready to Ship" },
                    { 4, "On Hand" },
                    { 5, "Inspect" },
                    { 6, "Cleaning" },
                    { 7, "Retired" },
                    { 8, "Damaged" },
                    { 9, "Repairing" },
                    { 10, "Lost" }
                });

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "MasterQuiltTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "MasterQuiltTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "MasterQuiltTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "MasterQuiltTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "MasterQuiltTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "MasterQuiltTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "MasterQuiltTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 8,
                column: "MasterQuiltTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 9,
                column: "MasterQuiltTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "QuiltTypes",
                keyColumn: "Id",
                keyValue: 10,
                column: "MasterQuiltTypeId",
                value: 4);

            migrationBuilder.CreateIndex(
                name: "IX_QuiltTypes_MasterQuiltTypeId",
                table: "QuiltTypes",
                column: "MasterQuiltTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pallets_PalletStatuses_PalletStatusId",
                table: "Pallets",
                column: "PalletStatusId",
                principalTable: "PalletStatuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltTypes_MasterQuiltTypes_MasterQuiltTypeId",
                table: "QuiltTypes",
                column: "MasterQuiltTypeId",
                principalTable: "MasterQuiltTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pallets_PalletStatuses_PalletStatusId",
                table: "Pallets");

            migrationBuilder.DropForeignKey(
                name: "FK_QuiltTypes_MasterQuiltTypes_MasterQuiltTypeId",
                table: "QuiltTypes");

            migrationBuilder.DropTable(
                name: "MasterQuiltTypes");

            migrationBuilder.DropTable(
                name: "PalletStatuses");

            migrationBuilder.DropIndex(
                name: "IX_QuiltTypes_MasterQuiltTypeId",
                table: "QuiltTypes");

            migrationBuilder.DropColumn(
                name: "MasterQuiltTypeId",
                table: "QuiltTypes");

            migrationBuilder.RenameColumn(
                name: "PalletStatusId",
                table: "Pallets",
                newName: "QuiltStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Pallets_PalletStatusId",
                table: "Pallets",
                newName: "IX_Pallets_QuiltStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pallets_QuiltStatuses_QuiltStatusId",
                table: "Pallets",
                column: "QuiltStatusId",
                principalTable: "QuiltStatuses",
                principalColumn: "Id");
        }
    }
}
