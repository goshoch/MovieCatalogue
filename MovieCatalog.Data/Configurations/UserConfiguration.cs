using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieCatalog.Data.Entities;

namespace MovieCatalog.Data.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasOne(u => u.Director)
                .WithOne()
                .HasForeignKey<User>(u => u.DirectorId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(u => u.Viewer)
                .WithOne()
                .HasForeignKey<User>(u => u.ViewerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
