using ErrorOr;

namespace MovieStore.Application.Features.Users.Errors
{
    public class UserErrors
    {
        public static Error NotFound => Error.NotFound(
            code: "User.NotFound",
            description: "The requested user profile was not found");
    }
}
