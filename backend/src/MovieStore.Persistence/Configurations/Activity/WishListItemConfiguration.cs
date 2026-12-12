using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStore.Domain.Entities.Activity;

namespace MovieStore.Persistence.Configurations.Activity
{
    public class WishListItemConfiguration : IEntityTypeConfiguration<WishListItem>
    {
        public void Configure(EntityTypeBuilder<WishListItem> builder)
        {
            // Primary Key
            builder.HasKey(w => new { w.UserId, w.MovieId });

            // User Relationship
            builder.HasOne(w => w.User)
                .WithMany(u => u.WishList)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Movie Relationship
            builder.HasOne(w => w.Movie)
                .WithMany()
                .HasForeignKey(w => w.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
