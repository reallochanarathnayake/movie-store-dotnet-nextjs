using MovieStore.Application.Features.Movies.DTOs;

namespace MovieStore.Application.Abstractions.Persistence.Movies
{
    public interface IMovieReadRepository
    {
        Task<IReadOnlyCollection<MovieListItemDto>> GetAllWithUserAsync(
            CancellationToken cancellationToken);

        Task<MovieDetailsDto?> GetDetailsBySlug(
            string slug, CancellationToken cancellationToken);
    }
}
