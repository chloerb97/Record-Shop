using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Record_Shop.Migrations
{
    /// <inheritdoc />
    public partial class SeedAlbums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Albums",
                columns: new[] { "Id", "Artist", "Genre", "ReleaseYear", "Stock", "Title" },
                values: new object[,]
                {
                    { 1, "J Dilla", "HipHop", 2006, 10, "Donuts" },
                    { 2, "Erykah Badu", "NeoSoul", 1997, 5, "Baduizm" },
                    { 3, "Fleetwood Mac", "Pop Rock", 1977, 8, "Rumours" },
                    { 4, "Marvin Gaye", "Soul", 1971, 13, "What's Going On?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
