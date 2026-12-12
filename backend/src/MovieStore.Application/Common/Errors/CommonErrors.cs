using ErrorOr;

namespace MovieStore.Application.Common.Errors
{
    public static class CommonErrors
    {
        public static Error Unauthorized => Error.Unauthorized(
            code: "User.Unauthorized",
            description: "You must be authenticated.");
    }
}
