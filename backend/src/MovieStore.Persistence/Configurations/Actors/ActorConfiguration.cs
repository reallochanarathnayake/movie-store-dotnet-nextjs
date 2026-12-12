using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStore.Domain.Entities.Actors;

namespace MovieStore.Persistence.Configurations.Actors
{
    public class ActorConfiguration : IEntityTypeConfiguration<Actor>
    {
        public void Configure(EntityTypeBuilder<Actor> builder)
        {
            // Configure required properties
            builder.Property(a => a.FullName)
                .HasMaxLength(150)
                .IsRequired();

            // Configure optional properties
            builder.Property(a => a.Nationality)
                .HasMaxLength(80);

            // Add Indx
            builder.HasIndex(a => a.FullName);
        }
    }
}
