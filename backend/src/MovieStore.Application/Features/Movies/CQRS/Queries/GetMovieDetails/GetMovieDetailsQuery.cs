using ErrorOr;
using Mediator;
using MovieStore.Application.Features.Movies.DTOs;

namespace MovieStore.Application.Features.Movies.CQRS.Queries.GetMovieDetails
{
    public record GetMovieDetailsQuery(string UrlOrSlug) : IQuery<ErrorOr<MovieDetailsDto>>
    {
    }
}
