using ErrorOr;
using FluentValidation;
using Mediator;
using MovieStore.Application.Abstractions.Identity;
using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Application.Common.Errors;
using MovieStore.Application.Common.Extensions;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Application.Features.Movies.Mappings;

namespace MovieStore.Application.Features.Movies.CQRS.Commands.CreateMovie
{
    public class CreateMovieCommandHandler(
        IMovieRepository movieRepository,
        IValidator<CreateMovieCommand> validator,
        ICurrentUser currentUser) : ICommandHandler<CreateMovieCommand, ErrorOr<MovieDto>>
    {
        public async ValueTask<ErrorOr<MovieDto>> Handle(
            CreateMovieCommand command,
            CancellationToken cancellationToken)
        {
            // Validate the incoming create movie request
            var validation = await validator.ValidateRequestAsync(command, cancellationToken);

            if (validation.IsError)
                return validation.Errors;

            // Check current user authentication status
            if (currentUser.UserId is null)
                return CommonErrors.Unauthorized;

            // Convert incoming request DTO into Movie entity
            var request = command.Movie.ToEntity(currentUser.UserId.Value);

            // Create new movie record in the database
            await movieRepository.AddAsync(request, cancellationToken);

            // Map created movie entity into DTO
            return request.ToDto();
        }
    }
}
