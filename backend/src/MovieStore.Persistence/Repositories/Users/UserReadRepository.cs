using Microsoft.EntityFrameworkCore;
using MovieStore.Application.Abstractions.Persistence.Users;
using MovieStore.Application.Features.Users.DTOs;
using MovieStore.Persistence.Data;

namespace MovieStore.Persistence.Repositories.Users
{
    public class UserReadRepository(ApplicationDbContext dbContext) : IUserReadRepository
    {
        public async Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await dbContext.UserProfiles
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    DisplayName = u.DisplayName,
                    FirstName = u.FirstName,
                    Bio = u.Bio,
                    AvatarUrl = u.AvatarUrl
                }).FirstOrDefaultAsync(cancellationToken);

            /*
                SELECT
                    u.id
                    u.display_name,
                    u.first_name,
                    u.bio,
                    u.avatar_url
                FROM user_profiles AS u
                WHERE u.id = @userId
             */
        }
    }
}
