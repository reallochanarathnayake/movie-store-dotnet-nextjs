using Microsoft.EntityFrameworkCore;
using MovieStore.Domain.Entities.Activity;
using MovieStore.Domain.Entities.Actors;
using MovieStore.Domain.Entities.Movies;
using MovieStore.Domain.Entities.Users;

namespace MovieStore.Persistence.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : DbContext(options)
    {
        // Users
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        // Movies
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        // Activity
        public DbSet<WishListItem> WishListItems => Set<WishListItem>();

        // Actors
        public DbSet<Actor> Actors => Set<Actor>();
        public DbSet<MovieActor> MovieActors => Set<MovieActor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }
    }
}
