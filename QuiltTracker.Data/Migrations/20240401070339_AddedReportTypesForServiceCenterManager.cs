using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class AddedReportTypesForServiceCenterManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DeleteData(
            //    table: "Locations",
            //    keyColumn: "Id",
            //    keyValue: 1);

            migrationBuilder.InsertData(
                table: "ReportRoles",
                columns: new[] { "Id", "IsActive", "ReportId", "RoleId" },
                values: new object[,]
                {
                    { 37, true, 9, 9 },
                    { 38, true, 10, 9 },
                    { 39, true, 1, 9 },
                    { 40, true, 3, 9 },
                    { 41, true, 5, 9 }
                });

            migrationBuilder.UpdateData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 1,
                column: "ShipmentLocationTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ShipmentLocationTypeId", "ValidateUserMapping" },
                values: new object[] { null, true });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ReportRoles",
                keyColumn: "Id",
                keyValue: 41);

            //migrationBuilder.InsertData(
            //    table: "Locations",
            //    columns: new[] { "Id", "Active", "Address", "Address2", "Address3", "City", "CreatedBy", "CreatedDate", "CustomerId", "IsEpicoreIntegrated", "Latitude", "LeasedInventoryScanned", "LocationPartyName", "LocationPartyPhoneNumber", "LocationTypeId", "Longitude", "Name", "PhoneNumber", "PurchasedInventoryScanned", "RegionId", "ShipToNum", "StateId", "SysRevID", "UpdatedBy", "UpdatedDate", "Zip", "isDeleted" },
            //    values: new object[] { 1, false, "QProducts & Services, Building #2, 3225 W. 167th Street", null, null, "Hazel Crest", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 41.586373m, null, null, null, null, -87.695411m, "Warehouse", null, null, null, null, 13, null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "60429", false });

            migrationBuilder.UpdateData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 1,
                column: "ShipmentLocationTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "RoleConfiguration",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ShipmentLocationTypeId", "ValidateUserMapping" },
                values: new object[] { 4, false });
        }
    }
}
