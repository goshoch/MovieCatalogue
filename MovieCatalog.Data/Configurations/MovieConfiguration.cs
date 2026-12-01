using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieCatalog.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MovieCatalog.Data.Configurations
{
    internal class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.Property(m => m.Title).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Description).HasMaxLength(500);
            builder.Property(m=>m.Genre).IsRequired().HasMaxLength(50);
            builder.Property(m => m.ReleaseYear).IsRequired();
            builder.Property(m=>m.Duration).IsRequired();
            builder.Property(m=>m.Rating).IsRequired();
            builder.Property(m=>m.Language).IsRequired();
            builder.HasOne(m => m.Director).WithMany(Director => Director.Movies).HasForeignKey(m => m.DirectorId).OnDelete(DeleteBehavior.Restrict);
            builder.HasData(new Movie
            {
                Id = 1,
                Title = "Inception",
                Genre = "Science Fiction",
                ReleaseYear = 2010,
                Duration = 148,
                DirectorId = 1,
                Description = "Inception is a 2010 science fiction action film written and directed by Christopher Nolan. The film stars Leonardo DiCaprio as a professional thief who steals information by infiltrating the subconscious of his targets.",
                Language = "English",
                Rating = 8.8
            },
            new Movie
            {
                Id = 2,
                Title = "The Godfather",
                Genre = "Crime",
                ReleaseYear = 1972,
                Duration = 175,
                DirectorId = 2,
                Description = "The Godfather is a 1972 American crime film directed by Francis Ford Coppola. It is based on the novel of the same name by Mario Puzo and follows the powerful Italian-American crime family of Don Vito Corleone.",
                Language = "English",
                Rating = 9.2
            },
            new Movie{
                Id=3,
                Title= "Taxi Driver",
        DirectorId= 3,
        Genre= "Crime",
        ReleaseYear= 1976,
        Duration= 114,
        Rating= 8.2,
        Language= "English",
        Description= "A lonely taxi driver in New York City becomes increasingly disturbed by the crime and decay around him."
            });
        }
    }
}
