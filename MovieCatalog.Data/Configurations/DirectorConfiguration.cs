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
            builder.HasData(new Director
            {
                Id = 1,
                FirstName = "Christopher",
                LastName = "Nolan",
                Nationality= "British-American",
                Biography = "Christopher Edward Nolan is a British-American film director, producer, and screenwriter. He is known for his complex storytelling and practical effects."
            },
            new Director
            {
                Id=2,
                FirstName = "Francis Ford",
                LastName = "Coppola",
                Nationality = "American",
                Biography = "Francis Ford Coppola is an American film director, producer, and screenwriter. He is best known for directing The Godfather trilogy and Apocalypse Now."
            });
            
        }
    }
}
