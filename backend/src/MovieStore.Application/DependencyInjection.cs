using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace MovieStore.Application
{
    public static class DependencyInjection
    {
        // Register application services into the dependency injection container
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            // Register all fluent validation validators
            services.AddValidatorsFromAssembly(
                typeof(DependencyInjection).Assembly);

            return services;
        }
    }
}
