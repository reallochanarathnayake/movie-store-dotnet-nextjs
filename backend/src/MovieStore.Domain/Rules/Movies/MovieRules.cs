using MovieStore.Domain.Args.Movies;
using MovieStore.Domain.Entities.Movies;
using MovieStore.Domain.Exceptions;

namespace MovieStore.Domain.Rules.Movies
{
    public class MovieRules
    {
        // Add domain level validation rules for create movie
        public static void ValidateCreation(CreateMovieInput request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new DomainException("Title is required");

            if (string.IsNullOrWhiteSpace(request.UrlSlug))
                throw new DomainException("Url Slug is required");

            if (request.GenreId == Guid.Empty)
                throw new DomainException("Genre is required");

            if (request.UserId == Guid.Empty)
                throw new DomainException("User is required");

            if (request.RuntimeMinutes <= 0)
                throw new DomainException("Runtime minuted must be greater than zero");

            if (request.ReleaseYear < 1888 || request.ReleaseYear > DateTime.UtcNow.Year + 5)
                throw new DomainException("Release year is out of range");
        }

        // Add domain level validation rules for publish movie
        public static void ValidatePublish(Movie movie)
        {
            if (movie.IsPublished)
                throw new DomainException("Movie is already published");

            if (string.IsNullOrEmpty(movie.PosterUrl))
                throw new DomainException("A poster is required to publish a movie");

            if (movie.Actors.Count == 0)
                throw new DomainException("At least one actor is requied to publish a movie");
        }

        // Add domain level validation rules for unpublish movie
        public static void ValidateUnpublish(Movie movie)
        {
            if (!movie.IsPublished)
                throw new DomainException("Movie is already unpublihed");
        }
    }
}
