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
    internal class ViewerReviewConfiguration : IEntityTypeConfiguration<ViewerReview>
    {
        public void Configure(EntityTypeBuilder<ViewerReview> builder)
        {
            builder.HasKey(ur => new { ur.ViewerId, ur.MovieId });
            builder.Property(ur => ur.Rating).IsRequired();
            builder.HasOne(ur => ur.Viewer)
                .WithMany(u => u.UserReviews)
                .HasForeignKey(ur => ur.ViewerId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(ur => ur.Movie).WithMany(m=>m.ViewerReviews).HasForeignKey(ur=>ur.MovieId).OnDelete(DeleteBehavior.Cascade);
            builder.HasData(new ViewerReview
            {
                ViewerId = 1,
                MovieId = 1,
                Rating = 9,
            },
            new ViewerReview
            {
                ViewerId = 2,
                MovieId = 2,
                Rating = 10,
            },
            new ViewerReview
            {
                ViewerId = 1,
                MovieId = 3,
                Rating = 10,
            });
        }
    
    }
}
