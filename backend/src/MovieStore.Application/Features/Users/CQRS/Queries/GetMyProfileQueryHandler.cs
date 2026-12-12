using ErrorOr;
using Mediator;
using MovieStore.Application.Abstractions.Identity;
using MovieStore.Application.Abstractions.Persistence.Users;
using MovieStore.Application.Common.Errors;
using MovieStore.Application.Features.Users.DTOs;
using MovieStore.Application.Features.Users.Errors;

namespace MovieStore.Application.Features.Users.CQRS.Queries
{
    public class GetMyProfileQueryHandler(
        IUserReadRepository userReadRepository,
        ICurrentUser currentUser) : IQueryHandler<GetMyProfileQuery, ErrorOr<UserDto>>
    {
        public async ValueTask<ErrorOr<UserDto>> Handle(
            GetMyProfileQuery query,
            CancellationToken cancellationToken)
        {
            // Check requested user is authenticated or not
            if (currentUser.UserId is null)
                return CommonErrors.Unauthorized;

            // Get current user's profile
            var profile = await userReadRepository
                .GetByIdAsync(currentUser.UserId.Value, cancellationToken);

            // If no profile found, return not found error with status code 404
            if (profile is null)
                return UserErrors.NotFound;

            // Return User Profile Dto
            return profile;
        }
    }
}
