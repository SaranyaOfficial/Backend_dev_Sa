using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class EmailScenarios : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmailScenarioId",
                table: "DistributionList",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmailScenarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailScenarios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EmailScenarios",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Reconciled Quilts Update" },
                    { 2, "Incomplete Shipment" },
                    { 3, "Wrong Quilt Delivery - Customer" },
                    { 4, "Quilt Status Update" },
                    { 5, "Wrong Quilt Delivery - Location" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DistributionList_EmailScenarioId",
                table: "DistributionList",
                column: "EmailScenarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_DistributionList_EmailScenarios_EmailScenarioId",
                table: "DistributionList",
                column: "EmailScenarioId",
                principalTable: "EmailScenarios",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DistributionList_EmailScenarios_EmailScenarioId",
                table: "DistributionList");

            migrationBuilder.DropTable(
                name: "EmailScenarios");

            migrationBuilder.DropIndex(
                name: "IX_DistributionList_EmailScenarioId",
                table: "DistributionList");

            migrationBuilder.DropColumn(
                name: "EmailScenarioId",
                table: "DistributionList");
        }
    }
}
