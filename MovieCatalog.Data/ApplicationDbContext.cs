using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data.Entities;

namespace MovieCatalog.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Director> Directors { get; set; }
        public DbSet<Viewer> Viewers { get; set; }
        public DbSet<ViewerReview> ViewerReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Director)
                .WithMany(d => d.Movies)
                .HasForeignKey(m => m.DirectorId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ViewerReview>().HasKey(x => new { x.ViewerId, x.MovieId });
            modelBuilder.Entity<ViewerReview>().HasOne(x => x.Viewer).WithMany(x => x.UserReviews)
                .HasForeignKey(x => x.ViewerId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ViewerReview>().HasOne(x => x.Movie).WithMany(x => x.ViewerReviews)
                .HasForeignKey(x => x.MovieId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.ApplyConfiguration(new Configurations.DirectorConfiguration());
            modelBuilder.ApplyConfiguration(new Configurations.MovieConfiguration());
            modelBuilder.ApplyConfiguration(new Configurations.UserConfiguration());
            modelBuilder.ApplyConfiguration(new Configurations.ViewerReviewConfiguration());
        }
    }
}
