using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class US_States_Seed_Data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_States_Country_CountryId",
                table: "States");

            migrationBuilder.AlterColumn<int>(
                name: "CountryId",
                table: "States",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "StateId",
                table: "Cities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "United States of America" });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Alabama" },
                    { 2, 1, "Alaska" },
                    { 3, 1, "Arizona" },
                    { 4, 1, "Arkansas" },
                    { 5, 1, "California" },
                    { 6, 1, "Colorado" },
                    { 7, 1, "Connecticut" },
                    { 8, 1, "Delaware" },
                    { 9, 1, "Florida" },
                    { 10, 1, "Georgia" },
                    { 11, 1, "Hawaii" },
                    { 12, 1, "Idaho" },
                    { 13, 1, "Illinois" },
                    { 14, 1, "Indiana" },
                    { 15, 1, "Iowa" },
                    { 16, 1, "Kansas" },
                    { 17, 1, "Kentucky" },
                    { 18, 1, "Louisiana" },
                    { 19, 1, "Maine" },
                    { 20, 1, "Maryland" },
                    { 21, 1, "Massachusetts" },
                    { 22, 1, "Michigan" },
                    { 23, 1, "Minnesota" },
                    { 24, 1, "Mississippi" },
                    { 25, 1, "Missouri" },
                    { 26, 1, "Montana" },
                    { 27, 1, "Nebraska" },
                    { 28, 1, "Nevada" },
                    { 29, 1, "New Hampshire" },
                    { 30, 1, "New Jersey" },
                    { 31, 1, "New Mexico" },
                    { 32, 1, "New York" },
                    { 33, 1, "North Carolina" },
                    { 34, 1, "North Dakota" },
                    { 35, 1, "Ohio" },
                    { 36, 1, "Oklahoma" },
                    { 37, 1, "Oregon" },
                    { 38, 1, "Pennsylvania" },
                    { 39, 1, "Rhode Island" },
                    { 40, 1, "South Carolina" },
                    { 41, 1, "South Dakota" },
                    { 42, 1, "Tennessee" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 43, 1, "Texas" },
                    { 44, 1, "Utah" },
                    { 45, 1, "Vermont" },
                    { 46, 1, "Virginia" },
                    { 47, 1, "Washington" },
                    { 48, 1, "West Virginia" },
                    { 49, 1, "Wisconsin" },
                    { 50, 1, "Wyoming" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities",
                column: "StateId",
                principalTable: "States",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_States_Country_CountryId",
                table: "States",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_States_Country_CountryId",
                table: "States");

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "CountryId",
                table: "States",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StateId",
                table: "Cities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_States_StateId",
                table: "Cities",
                column: "StateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_States_Country_CountryId",
                table: "States",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
