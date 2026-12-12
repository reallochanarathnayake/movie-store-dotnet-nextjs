using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Application.Abstractions.Persistence.Users;
using MovieStore.Persistence.Data;
using MovieStore.Persistence.Repositories.Movies;
using MovieStore.Persistence.Repositories.Users;

namespace MovieStore.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(
            this IServiceCollection services,
            string? dbConnectionString = null)
        {
            // Register spplication db context and setup postgresql database driver
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options
                    .UseNpgsql(dbConnectionString)
                    .UseSnakeCaseNamingConvention();
            });

            // Register services in the IServiceCollection with it's
            // implementation and the service lifetime
            // When everytime new http requests ask for the service IServiceProvider will
            // finds the implenation of the registered service
            // in IServiceCollection roslve it and create new implementation instances
            // per each http request
            services.AddScoped<IMovieRepository, MovieRepository>();
            services.AddScoped<IMovieReadRepository, MovieReadRepository>();
            services.AddScoped<IUserReadRepository, UserReadRepository>();

            return services;
        }
    }
}
