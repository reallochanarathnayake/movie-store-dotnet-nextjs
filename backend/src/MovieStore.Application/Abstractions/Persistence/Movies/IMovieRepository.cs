using MovieStore.Application.Abstractions.Persistence.Common;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Application.Abstractions.Persistence.Movies
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IReadOnlyCollection<MovieListItemDto>> GetAllWithUserAsync(
            CancellationToken cancellationToken);

        Task<MovieDetailsDto?> GetDetailsBySlug(
            string slug, CancellationToken cancellationToken);
    }
}
