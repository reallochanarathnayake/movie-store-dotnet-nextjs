using FluentValidation;

namespace MovieStore.Application.Features.Movies.CQRS.Commands.CreateMovie
{
    public sealed class CreateMovieCommandValidator
        : AbstractValidator<CreateMovieCommand>
    {
        public CreateMovieCommandValidator()
        {
            RuleFor(x => x.Movie)
                .NotNull()
                .WithMessage("Movie information is required");

            When(x => x.Movie is not null, () =>
            {
                RuleFor(x => x.Movie.Title)
                    .NotEmpty()
                    .WithMessage("Movie title is required")
                    .MinimumLength(3)
                    .MaximumLength(200);

                RuleFor(x => x.Movie.GenreId)
                    .NotEmpty()
                    .WithMessage("Genre is required");

                RuleFor(x => x.Movie.ReleaseYear)
                    .InclusiveBetween(1888, DateTime.UtcNow.Year + 5);

                RuleFor(x => x.Movie.RuntimeMinutes)
                    .GreaterThan(0)
                    .LessThanOrEqualTo(6000);

                RuleFor(x => x.Movie.PosterUrl)
                    .MaximumLength(2048)
                    .When(x => x.Movie.PosterUrl is not null);
            });
        }
    }
}
