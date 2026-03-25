using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CityBreaks.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "country_code", "country_name" },
                values: new object[,]
                {
                    { 1, "GB", "United Kingdom" },
                    { 2, "FR", "France" },
                    { 3, "ES", "Spain" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "country_id", "name" },
                values: new object[,]
                {
                    { 1, 1, "London" },
                    { 2, 2, "Paris" },
                    { 3, 3, "Barcelona" },
                    { 4, 3, "Madrid" }
                });

            migrationBuilder.InsertData(
                table: "Properties",
                columns: new[] { "Id", "city_id", "name", "price_per_night" },
                values: new object[,]
                {
                    { 1, 1, "The Grand Hotel", 150.00m },
                    { 2, 1, "Riverside Inn", 90.00m },
                    { 3, 2, "Eiffel View Apartments", 120.00m },
                    { 4, 3, "Ramblas Hostel", 45.00m },
                    { 5, 4, "Madrid Centro Suites", 80.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
