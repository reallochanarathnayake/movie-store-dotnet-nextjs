using MovieStore.Application.Features.Users.DTOs;

namespace MovieStore.Application.Abstractions.Persistence.Users
{
    public interface IUserReadRepository
    {
        Task<UserDto?> GetByIdAsync(
            Guid userId,
            CancellationToken cancellationToken);
    }
}
