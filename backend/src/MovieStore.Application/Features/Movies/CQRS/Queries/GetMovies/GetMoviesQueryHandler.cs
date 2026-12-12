using Mediator;
using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Application.Features.Movies.DTOs;

namespace MovieStore.Application.Features.Movies.CQRS.Queries.GetMovies
{
    public class GetMoviesQueryHandler(
        IMovieReadRepository movieReadRepository)
        : IQueryHandler<GetMoviesQuery, IReadOnlyCollection<MovieListItemDto>>
    {
        // Returns lists of movies with its published user
        public async ValueTask<IReadOnlyCollection<MovieListItemDto>> Handle(
            GetMoviesQuery query,
            CancellationToken cancellationToken)
        {
            return await movieReadRepository.GetAllWithUserAsync(cancellationToken);
        }
    }
}
