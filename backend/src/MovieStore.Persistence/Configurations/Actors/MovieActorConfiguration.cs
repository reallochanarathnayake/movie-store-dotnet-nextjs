using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStore.Domain.Entities.Actors;

namespace MovieStore.Persistence.Configurations.Actors
{
    public class MovieActorConfiguration : IEntityTypeConfiguration<MovieActor>
    {
        public void Configure(EntityTypeBuilder<MovieActor> builder)
        {
            // Primary Key
            builder.HasKey(ma => new { ma.ActorId, ma.MovieId });

            // Configure optional properties
            builder.Property(ma => ma.CharacterName)
                .HasMaxLength(150);

            // Actor Relationship
            builder.HasOne(ma => ma.Actor)
                .WithMany(a => a.MovieActors)
                .HasForeignKey(ma => ma.ActorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Movie Relationship
            builder.HasOne(ma => ma.Movie)
                .WithMany(m => m.Actors)
                .HasForeignKey(ma => ma.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            // Add Indexes
            builder.HasIndex(ma => new { ma.MovieId, ma.SortOrder });
        }
    }
}
