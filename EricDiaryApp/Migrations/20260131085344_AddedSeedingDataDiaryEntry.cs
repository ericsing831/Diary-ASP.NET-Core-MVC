using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EricDiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "DateTime", "Title" },
                values: new object[,]
                {
                    { 1, "This is the content of my first diary.", new DateTime(2026, 1, 31, 3, 31, 9, 896, DateTimeKind.Local).AddTicks(1448), "My First Diary" },
                    { 2, "Second day of my diary...", new DateTime(2026, 1, 31, 3, 31, 9, 896, DateTimeKind.Local).AddTicks(1448), "My Second Diary" },
                    { 3, "Third day of my diary...", new DateTime(2026, 1, 31, 3, 31, 9, 896, DateTimeKind.Local).AddTicks(1448), "My Third Diary" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
