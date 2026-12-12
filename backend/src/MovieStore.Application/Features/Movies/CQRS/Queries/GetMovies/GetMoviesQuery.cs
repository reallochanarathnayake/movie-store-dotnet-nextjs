using Mediator;
using MovieStore.Application.Features.Movies.DTOs;

namespace MovieStore.Application.Features.Movies.CQRS.Queries.GetMovies
{
    public record GetMoviesQuery : IQuery<IReadOnlyCollection<MovieListItemDto>>
    {
    }
}
