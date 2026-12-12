using MovieStore.Api.Endpoints;

namespace MovieStore.Api.Extensions
{
    public static class EndpointsExtensions
    {
        public static WebApplication MapEndpoints(this WebApplication app)
        {
            // Register Movie Endpoints
            app.MapMovieEndpoints();

            // Register User Endpoints
            app.MapUserEndpoints();

            return app;
        }
    }
}
