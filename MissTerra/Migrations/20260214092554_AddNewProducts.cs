using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MissTerra.Migrations
{
    /// <inheritdoc />
    public partial class AddNewProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Price", "StockQuantity", "SuitType" },
                values: new object[,]
                {
                    { 13, "Premium unstitched lawn frock.", "/images/p13.jpg", "Sage Lawn ", 4999m, 25, "Three Piece" },
                    { 14, "Unstitched three piece lawn suit with chiffon dupatta.", "/images/p14.jpg", "Blush Embroidered Three Piece", 3000m, 15, "Three Piece" },
                    { 15, "Elegant unstitched three piece with subtle embroidery.", "/images/p15.jpg", "luxury Lawn", 2000m, 20, "Three Piece" },
                    { 16, "Luxury unstitched festive lawn collection with embroidered dupatta.", "/images/p16.jpg", "Rose Pink Festive Three Piece", 4999m, 18, "Three Piece" },
                    { 17, "Premium unstitched lawn frock.", "/images/p17.jpg", "Sage Lawn ", 4999m, 25, "Three Piece" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);
        }
    }
}
