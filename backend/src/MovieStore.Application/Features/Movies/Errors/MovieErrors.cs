using ErrorOr;

namespace MovieStore.Application.Features.Movies.Errors
{
    public static class MovieErrors
    {
        public static Error NotFound => Error.NotFound(
            code: "Movie.NotFound",
            description: "The requested movie was not found");

        public static Error AlreadyExists => Error.Conflict(
            code: "Movie.AlreadyExists",
            description: "A movie with these details already exists");
    }
}
