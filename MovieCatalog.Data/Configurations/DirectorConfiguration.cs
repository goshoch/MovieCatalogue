using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieCatalog.Data.Entities;
namespace MovieCatalog.Data.Configurations
{
    internal class DirectorConfiguration : IEntityTypeConfiguration<Director>
    {
        public void Configure(EntityTypeBuilder<Director> builder)
        {
            builder.Property(d=>d.FirstName).IsRequired().HasMaxLength(30);
            builder.Property(d=>d.LastName).IsRequired().HasMaxLength(30);
            builder.Property(d => d.BirthDate).IsRequired();
            builder.Property(d => d.Nationality).IsRequired();
            builder.Property(d => d.Biography).HasMaxLength(500);
            builder.HasData(new Director
            {
                Id = 1,
                FirstName = "Christopher",
                LastName = "Nolan",
                BirthDate= new DateTime(1970, 7, 30),
                Nationality = "British-American",
                Biography = "Christopher Edward Nolan is a British-American film director, producer, and screenwriter. He is known for his complex storytelling and practical effects."
            },
            new Director
            {
                Id=2,
                FirstName = "Francis Ford",
                LastName = "Coppola",
                BirthDate=new DateTime(1939, 4, 7),
                Nationality = "American",
                Biography = "Francis Ford Coppola is an American film director, producer, and screenwriter. He is best known for directing The Godfather trilogy and Apocalypse Now."
            },
            new Director
            {
                Id=3,
        FirstName= "Martin",
        LastName= "Scorsese",
        BirthDate= new DateTime(1942,11,17),
        Nationality= "American",
        Biography= "Martin Charles Scorsese is an American film director, producer, screenwriter, and actor. He is widely regarded as one of the most significant and influential filmmakers in cinematic history."
            });
            
        }
    }
}
