using MovieStore.Application.Abstractions.Identity;
using System.Security.Claims;

namespace MovieStore.Api.Identity
{
    // This class provides access to currently authenticated user's data
    public class CurrentUser(
        IHttpContextAccessor accessor) : ICurrentUser
    {
        // ASP.NET Core validate the access token JWT and create a ClaimsPrincipal,
        // We can access that CliamsPrincipal using the HttpContext.User property
        // The User contains the requested user's ClaimsPrinciple
        private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

        public Guid? UserId
        {
            get
            {
                // Get user id from JWT "sub" claim
                var sub = Principal?.FindFirstValue("sub");

                // Return null if the sub claim is invalid
                return Guid.TryParse(sub, out var id) ? id : null;
            }
        }

        // Check current request belongs to a authenticated user or not
        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
    }
}
