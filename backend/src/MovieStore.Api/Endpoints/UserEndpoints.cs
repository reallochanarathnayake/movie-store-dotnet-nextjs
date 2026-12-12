using Mediator;
using MovieStore.Api.Extensions;
using MovieStore.Application.Features.Users.CQRS.Queries;

namespace MovieStore.Api.Endpoints
{
    public static class UserEndpoints
    {
        public static RouteGroupBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/users")
                .WithTags("Users");

            // Endpoint: GET api/users/me
            group.MapGet("/me", GetMyProfile)
                .RequireAuthorization();

            return group;
        }

        // Handles: api/users/me
        private async static Task<IResult> GetMyProfile(
            ISender sender,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetMyProfileQuery(), cancellationToken);

            // If any error occured, return structured error response
            if (result.IsError)
                return result.Errors.ToFail();

            // Return user profile with 200 OK
            return Results.Ok(result.Value);
        }
    }
}
