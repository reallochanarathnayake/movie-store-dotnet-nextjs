using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Persistence.Configurations.Movies
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            // Configure required proprties
            builder.Property(m => m.Title)
                .HasMaxLength(200);

            builder.Property(m => m.UrlSlug)
                .HasMaxLength(220);

            // User Relationship
            builder.HasOne(m => m.User)
                .WithMany(u => u.Movies)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Genre Relationship
            builder.HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Add Indexes
            builder.HasIndex(m => m.UrlSlug)
                .IsUnique();

            builder.HasIndex(m => new { m.IsPublished, m.ReleaseYear });
        }
    }
}
