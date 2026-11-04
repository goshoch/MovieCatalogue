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
    internal class UserReviewConfiguration : IEntityTypeConfiguration<UserReview>
    {
        public void Configure(EntityTypeBuilder<UserReview> builder)
        {
            builder.HasData(new UserReview
            {
                UserId = 1,
                MovieId = 1,
                Rating = 9,
            },
            new UserReview
            {
                UserId = 2,
                MovieId = 2,
                Rating = 10,
            });
        }
    
    }
}
