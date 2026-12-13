using ErrorOr;
using Mediator;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Application.Features.Movies.Requests;

namespace MovieStore.Application.Features.Movies.CQRS.Commands.CreateMovie
{
    public record CreateMovieCommand(CreateMovieRequest Movie)
        : ICommand<ErrorOr<MovieDto>>;
}
