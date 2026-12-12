using ErrorOr;
using Mediator;
using MovieStore.Application.Features.Users.DTOs;

namespace MovieStore.Application.Features.Users.CQRS.Queries
{
    public record GetMyProfileQuery
        : IQuery<ErrorOr<UserDto>>
    {
    }
}
