using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ApiStart.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedDatas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Age", "CreatedDate", "Email", "FullName" },
                values: new object[,]
                {
                    { 1, 18, new DateTime(2026, 3, 31, 11, 27, 24, 771, DateTimeKind.Local).AddTicks(9609), "aytac@gmail.com", "Aytac Ehmedova" },
                    { 2, 15, new DateTime(2026, 3, 31, 11, 27, 24, 771, DateTimeKind.Local).AddTicks(9614), "ali@gmail.com", "Ali Salahov" },
                    { 3, 20, new DateTime(2026, 3, 31, 11, 27, 24, 771, DateTimeKind.Local).AddTicks(9617), "yusif@gmail.com", "Yusif Melikov" },
                    { 4, 18, new DateTime(2026, 3, 31, 11, 27, 24, 771, DateTimeKind.Local).AddTicks(9621), "zamin@gmail.com", "Zamin Memmedov" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
