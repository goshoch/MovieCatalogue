using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieCatalog.Data.Migrations
{
    /// <inheritdoc />
    public partial class mig3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Directors",
                columns: new[] { "Id", "Biography", "BirthDate", "FirstName", "LastName", "Nationality" },
                values: new object[,]
                {
                    { 1, "Christopher Edward Nolan is a British-American film director, producer, and screenwriter. He is known for his complex storytelling and practical effects.", new DateTime(1970, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Christopher", "Nolan", "British-American" },
                    { 2, "Francis Ford Coppola is an American film director, producer, and screenwriter. He is best known for directing The Godfather trilogy and Apocalypse Now.", new DateTime(1939, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Francis Ford", "Coppola", "American" }
                });

            migrationBuilder.InsertData(
                table: "Viewers",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "John", "Doe" },
                    { 2, "Jane", "Doe" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Description", "DirectorId", "Duration", "Genre", "Language", "Rating", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Inception is a 2010 science fiction action film written and directed by Christopher Nolan. The film stars Leonardo DiCaprio as a professional thief who steals information by infiltrating the subconscious of his targets.", 1, 148, "Science Fiction", "English", 8.8000000000000007, 2010, "Inception" },
                    { 2, "The Godfather is a 1972 American crime film directed by Francis Ford Coppola. It is based on the novel of the same name by Mario Puzo and follows the powerful Italian-American crime family of Don Vito Corleone.", 2, 175, "Crime", "English", 9.1999999999999993, 1972, "The Godfather" }
                });

            migrationBuilder.InsertData(
                table: "UserReviews",
                columns: new[] { "MovieId", "viewerId", "Rating" },
                values: new object[,]
                {
                    { 1, 1, 9.0 },
                    { 2, 2, 10.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserReviews",
                keyColumns: new[] { "MovieId", "viewerId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "UserReviews",
                keyColumns: new[] { "MovieId", "viewerId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Viewers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Viewers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
