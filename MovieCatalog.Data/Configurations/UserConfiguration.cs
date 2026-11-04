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
    internal class UserConfiguration :IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasData(new User
            {
                Id = 1,
                FirstName = "John",
                LastName= "Doe"
            },
            new User
            {
                Id=2,
                FirstName = "Jane",
                LastName = "Doe"
            });
        }
    
    }
}
