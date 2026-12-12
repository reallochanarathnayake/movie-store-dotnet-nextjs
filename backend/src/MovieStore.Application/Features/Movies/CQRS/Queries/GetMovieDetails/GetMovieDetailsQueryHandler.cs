using ErrorOr;
using Mediator;
using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Application.Features.Movies.Errors;

namespace MovieStore.Application.Features.Movies.CQRS.Queries.GetMovieDetails
{
    public class GetMovieDetailsQueryHandler(
        IMovieReadRepository movieReadRepository)
        : IQueryHandler<GetMovieDetailsQuery, ErrorOr<MovieDetailsDto>>
    {
        public async ValueTask<ErrorOr<MovieDetailsDto>> Handle(
            GetMovieDetailsQuery query,
            CancellationToken cancellationToken)
        {
            var movie = await movieReadRepository.GetDetailsBySlug(
                query.UrlOrSlug, cancellationToken);

            if (movie is null)
                return MovieErrors.NotFound;

            return movie;
        }
    }
}
