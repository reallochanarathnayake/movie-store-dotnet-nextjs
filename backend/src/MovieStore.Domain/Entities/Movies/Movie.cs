using MovieStore.Domain.Args.Movies;
using MovieStore.Domain.Entities.Actors;
using MovieStore.Domain.Entities.Common;
using MovieStore.Domain.Entities.Users;
using MovieStore.Domain.Rules.Movies;

namespace MovieStore.Domain.Entities.Movies
{
    public class Movie : BaseEntity
    {
        public string Title { get; private set; } = null!;
        public string UrlSlug { get; private set; } = null!;

        public Guid UserId { get; private set; }
        public UserProfile User { get; private set; } = null!;

        public Guid GenreId { get; private set; }
        public Genre Genre { get; private set; } = null!;

        public int ReleaseYear { get; private set; }
        public int RuntimeMinutes { get; private set; }
        public bool IsPublished { get; private set; } = true;
        public string? PosterUrl { get; private set; }

        private readonly List<MovieActor> _actors = [];
        public IReadOnlyCollection<MovieActor> Actors => _actors.AsReadOnly();

        private Movie() {}

        // Domain Methods
        public static Movie Create(CreateMovieInput request)
        {
            MovieRules.ValidateCreation(request);

            return new Movie
            {
                Title = request.Title,
                GenreId = request.GenreId,
                UrlSlug = request.UrlSlug,
                UserId = request.UserId,
                RuntimeMinutes = request.RuntimeMinutes,
                ReleaseYear = request.ReleaseYear,
                PosterUrl = request.PosterUrl
            };
        }

        public void Publish()
        {
            MovieRules.ValidatePublish(this);

            IsPublished = true;
        }

        public void UnPublish()
        {
            MovieRules.ValidateUnpublish(this);

            IsPublished = false;
        }
    }
}
