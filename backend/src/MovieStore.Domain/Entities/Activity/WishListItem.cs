using MovieStore.Domain.Entities.Movies;
using MovieStore.Domain.Entities.Users;

namespace MovieStore.Domain.Entities.Activity
{
    public class WishListItem
    {
        public Guid UserId { get; set; }
        public UserProfile User { get; set; } = null!;

        public Guid MovieId { get; set; }
        public Movie Movie { get; set; } = null!;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
