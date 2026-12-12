using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Persistence.Configurations.Movies
{
    public class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            // Configure Required properties
            builder.Property(g => g.Name)
                .HasMaxLength(80);

            // Add Indexes
            builder.HasIndex(g => g.UrlSlug)
                .IsUnique();
        }
    }
}
