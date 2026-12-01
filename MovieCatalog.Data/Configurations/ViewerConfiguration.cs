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
    internal class ViewerConfiguration :IEntityTypeConfiguration<Viewer>
    {
        public void Configure(EntityTypeBuilder<Viewer> builder)
        {
            builder.Property(x=>x.FirstName).IsRequired().HasMaxLength(30);
            builder.Property(x=>x.LastName).IsRequired().HasMaxLength(30);

            builder.HasData(new Viewer
            {
                Id = 1,
                FirstName = "John",
                LastName= "Doe"
            },
            new Viewer
            {
                Id=2,
                FirstName = "Jane",
                LastName = "Doe"
            });
        }
    
    }
}
