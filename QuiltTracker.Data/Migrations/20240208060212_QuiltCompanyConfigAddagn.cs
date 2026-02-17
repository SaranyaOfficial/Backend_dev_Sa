using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class QuiltCompanyConfigAddagn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Counter",
                table: "Quilts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsConsigned",
                table: "Quilts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsed",
                table: "Quilts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TransferOrderId",
                table: "Quilts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferOrderId",
                table: "QuiltLocations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                table: "Company",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "QuiltAction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltAction", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoleConfiguration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ShipmentLocationTypeId = table.Column<int>(type: "int", nullable: true),
                    AllowMockPalletShipment = table.Column<bool>(type: "bit", nullable: false),
                    ValidateUserMapping = table.Column<bool>(type: "bit", nullable: false),
                    AssignAndShipAllowed = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleConfiguration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleConfiguration_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleConfiguration_LocationTypes_ShipmentLocationTypeId",
                        column: x => x.ShipmentLocationTypeId,
                        principalTable: "LocationTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuiltHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuiltId = table.Column<int>(type: "int", nullable: false),
                    QuiltActionId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuiltHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuiltHistory_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuiltHistory_QuiltAction_QuiltActionId",
                        column: x => x.QuiltActionId,
                        principalTable: "QuiltAction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuiltHistory_Quilts_QuiltId",
                        column: x => x.QuiltId,
                        principalTable: "Quilts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InventoryStatusConfiguration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleConfigurationId = table.Column<int>(type: "int", nullable: false),
                    QuiltStatusId = table.Column<int>(type: "int", nullable: false),
                    IsAssignedInventoryFilter = table.Column<bool>(type: "bit", nullable: false),
                    IsInStockInventoryFilter = table.Column<bool>(type: "bit", nullable: false),
                    IsForQuiltStatusChange = table.Column<bool>(type: "bit", nullable: false),
                    IsForReconcile = table.Column<bool>(type: "bit", nullable: false),
                    IsForAssignment = table.Column<bool>(type: "bit", nullable: false),
                    IsForPalletCreation = table.Column<bool>(type: "bit", nullable: false),
                    IsForPalletStatusChange = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryStatusConfiguration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryStatusConfiguration_QuiltStatuses_QuiltStatusId",
                        column: x => x.QuiltStatusId,
                        principalTable: "QuiltStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryStatusConfiguration_RoleConfiguration_RoleConfigurationId",
                        column: x => x.RoleConfigurationId,
                        principalTable: "RoleConfiguration",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceiveShipmentConfiguration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryStatusConfigurationId = table.Column<int>(type: "int", nullable: false),
                    FromLocationTypeId = table.Column<int>(type: "int", nullable: false),
                    QuiltMappingStatusId = table.Column<int>(type: "int", nullable: true),
                    ReceiveQuiltStatusId = table.Column<int>(type: "int", nullable: true),
                    OverridePrivateCustomer = table.Column<bool>(type: "bit", nullable: false),
                    AutoShipmentAllowed = table.Column<bool>(type: "bit", nullable: false),
                    KeepCustomerMapping = table.Column<bool>(type: "bit", nullable: false),
                    ResetEOLCount = table.Column<bool>(type: "bit", nullable: false),
                    UnassignFromCustomer = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiveShipmentConfiguration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiveShipmentConfiguration_InventoryStatusConfiguration_InventoryStatusConfigurationId",
                        column: x => x.InventoryStatusConfigurationId,
                        principalTable: "InventoryStatusConfiguration",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceiveShipmentConfiguration_LocationTypes_FromLocationTypeId",
                        column: x => x.FromLocationTypeId,
                        principalTable: "LocationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceiveShipmentConfiguration_QuiltStatuses_QuiltMappingStatusId",
                        column: x => x.QuiltMappingStatusId,
                        principalTable: "QuiltStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiveShipmentConfiguration_QuiltStatuses_ReceiveQuiltStatusId",
                        column: x => x.ReceiveQuiltStatusId,
                        principalTable: "QuiltStatuses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ShipmentConfiguration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryStatusConfigurationId = table.Column<int>(type: "int", nullable: false),
                    ShipmentTypeId = table.Column<int>(type: "int", nullable: false),
                    ToLocationTypeId = table.Column<int>(type: "int", nullable: false),
                    IncreseEOLCount = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentConfiguration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShipmentConfiguration_InventoryStatusConfiguration_InventoryStatusConfigurationId",
                        column: x => x.InventoryStatusConfigurationId,
                        principalTable: "InventoryStatusConfiguration",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShipmentConfiguration_LocationTypes_ToLocationTypeId",
                        column: x => x.ToLocationTypeId,
                        principalTable: "LocationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShipmentConfiguration_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 1,
                column: "Region",
                value: "US");

            migrationBuilder.UpdateData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 2,
                column: "Region",
                value: "APAC");

            migrationBuilder.UpdateData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 3,
                column: "Region",
                value: "INDIA");

            migrationBuilder.UpdateData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 4,
                column: "Region",
                value: "EU");

            migrationBuilder.InsertData(
                table: "QuiltAction",
                columns: new[] { "Id", "Action", "IsActive" },
                values: new object[,]
                {
                    { 1, "Status Changed to", true },
                    { 2, "Added to pallet", true },
                    { 3, "Removed from pallet", true },
                    { 4, "Assigned to Customer", true },
                    { 5, "Unassigned from Customer", true },
                    { 6, "Shipped to Location", true },
                    { 7, "Received at Location", true },
                    { 8, "Reconciled to Status", true },
                    { 9, "Marked Private to Customer", true },
                    { 10, "Removed from Private Quilt", true },
                    { 11, "Removed from Shipment", true },
                    { 12, "EOL Reached", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuiltLocations_TransferOrderId",
                table: "QuiltLocations",
                column: "TransferOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStatusConfiguration_QuiltStatusId",
                table: "InventoryStatusConfiguration",
                column: "QuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStatusConfiguration_RoleConfigurationId",
                table: "InventoryStatusConfiguration",
                column: "RoleConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_OrderId",
                table: "QuiltHistory",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_QuiltActionId",
                table: "QuiltHistory",
                column: "QuiltActionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuiltHistory_QuiltId",
                table: "QuiltHistory",
                column: "QuiltId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiveShipmentConfiguration_FromLocationTypeId",
                table: "ReceiveShipmentConfiguration",
                column: "FromLocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiveShipmentConfiguration_InventoryStatusConfigurationId",
                table: "ReceiveShipmentConfiguration",
                column: "InventoryStatusConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiveShipmentConfiguration_QuiltMappingStatusId",
                table: "ReceiveShipmentConfiguration",
                column: "QuiltMappingStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiveShipmentConfiguration_ReceiveQuiltStatusId",
                table: "ReceiveShipmentConfiguration",
                column: "ReceiveQuiltStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleConfiguration_RoleId",
                table: "RoleConfiguration",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleConfiguration_ShipmentLocationTypeId",
                table: "RoleConfiguration",
                column: "ShipmentLocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentConfiguration_InventoryStatusConfigurationId",
                table: "ShipmentConfiguration",
                column: "InventoryStatusConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentConfiguration_ShipmentTypeId",
                table: "ShipmentConfiguration",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentConfiguration_ToLocationTypeId",
                table: "ShipmentConfiguration",
                column: "ToLocationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuiltLocations_Orders_TransferOrderId",
                table: "QuiltLocations",
                column: "TransferOrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuiltLocations_Orders_TransferOrderId",
                table: "QuiltLocations");

            migrationBuilder.DropTable(
                name: "QuiltHistory");

            migrationBuilder.DropTable(
                name: "ReceiveShipmentConfiguration");

            migrationBuilder.DropTable(
                name: "ShipmentConfiguration");

            migrationBuilder.DropTable(
                name: "QuiltAction");

            migrationBuilder.DropTable(
                name: "InventoryStatusConfiguration");

            migrationBuilder.DropTable(
                name: "RoleConfiguration");

            migrationBuilder.DropIndex(
                name: "IX_QuiltLocations_TransferOrderId",
                table: "QuiltLocations");

            migrationBuilder.DropColumn(
                name: "Counter",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "IsConsigned",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "IsUsed",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "TransferOrderId",
                table: "Quilts");

            migrationBuilder.DropColumn(
                name: "TransferOrderId",
                table: "QuiltLocations");

            migrationBuilder.DropColumn(
                name: "Region",
                table: "Company");
        }
    }
}
