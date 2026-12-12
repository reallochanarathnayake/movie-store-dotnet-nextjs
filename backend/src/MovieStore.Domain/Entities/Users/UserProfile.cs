using MovieStore.Domain.Entities.Activity;
using MovieStore.Domain.Entities.Common;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Domain.Entities.Users
{
    public class UserProfile : BaseEntity
    {
        public required string DisplayName { get; set; }
        public required string FirstName { get; set; }
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }

        private readonly List<Movie> _movies = [];
        private readonly List<WishListItem> _wishlist = [];

        public IReadOnlyCollection<Movie> Movies => _movies.AsReadOnly();
        public ICollection<WishListItem> WishList => _wishlist.AsReadOnly();
    }
}
