using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCatalog.Data.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Directors",
                columns: new[] { "Id", "Biography", "BirthDate", "FirstName", "LastName", "Nationality" },
                values: new object[] { 3, "Martin Charles Scorsese is an American film director, producer, screenwriter, and actor. He is widely regarded as one of the most significant and influential filmmakers in cinematic history.", new DateTime(1942, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Martin", "Scorsese", "American" });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Description", "DirectorId", "Duration", "Genre", "Language", "Rating", "ReleaseYear", "Title" },
                values: new object[] { 3, "A lonely taxi driver in New York City becomes increasingly disturbed by the crime and decay around him.", 3, 114, "Crime", "English", 8.1999999999999993, 1976, "Taxi Driver" });

            migrationBuilder.InsertData(
                table: "UserReviews",
                columns: new[] { "MovieId", "viewerId", "Rating" },
                values: new object[] { 3, 1, 10.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserReviews",
                keyColumns: new[] { "MovieId", "viewerId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
