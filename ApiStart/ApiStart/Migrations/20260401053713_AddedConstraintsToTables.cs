using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ApiStart.Migrations
{
    /// <inheritdoc />
    public partial class AddedConstraintsToTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Teachers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Educations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Age_Range",
                table: "Teachers",
                sql: "[Age] >= 25 AND [Age] <= 65");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Age_Range",
                table: "Teachers");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Teachers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Educations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Age", "CreatedDate", "Email", "FullName" },
                values: new object[,]
                {
                    { 1, 18, new DateTime(2026, 4, 1, 9, 25, 3, 942, DateTimeKind.Local).AddTicks(981), "aytac@gmail.com", "Aytac Ehmedova" },
                    { 2, 15, new DateTime(2026, 4, 1, 9, 25, 3, 942, DateTimeKind.Local).AddTicks(982), "ali@gmail.com", "Ali Salahov" },
                    { 3, 20, new DateTime(2026, 4, 1, 9, 25, 3, 942, DateTimeKind.Local).AddTicks(985), "yusif@gmail.com", "Yusif Melikov" },
                    { 4, 18, new DateTime(2026, 4, 1, 9, 25, 3, 942, DateTimeKind.Local).AddTicks(987), "zamin@gmail.com", "Zamin Memmedov" }
                });
        }
    }
}
