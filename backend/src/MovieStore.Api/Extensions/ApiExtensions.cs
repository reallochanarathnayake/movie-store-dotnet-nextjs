using MovieStore.Api.ExceptionHandling;
using MovieStore.Api.Identity;
using MovieStore.Application.Abstractions.Identity;
using MovieStore.Application.Common.Behaviors;

namespace MovieStore.Api.Extensions
{
    public static class ApiExtensions
    {
        // Register services required by the API layer
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            // This service will used to access to the requested user's HttpContxt
            // from services which can't access it directly
            services.AddHttpContextAccessor();

            // Basically this means if someone request ICurrentUser,
            // Create and provider a new CurrentUser Instance
            // We use AddScoped to create a new instance per each request
            services.AddScoped<ICurrentUser, CurrentUser>();

            // Register mediator service to the DI Container
            services.AddMediator(options =>
            {
                // Mediator instance will be created per each HTTP request
                options.ServiceLifetime = ServiceLifetime.Scoped;
                options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
            });

            // Register global exception handler
            services.AddExceptionHandler<GlobalExceptionHandler>();

            // Register problem details service
            services.AddProblemDetails();

            return services;
        }
    }
}
