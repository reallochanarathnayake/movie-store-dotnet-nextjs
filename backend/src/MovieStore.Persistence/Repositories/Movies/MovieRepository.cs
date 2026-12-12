using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Domain.Entities.Movies;
using MovieStore.Persistence.Data;
using MovieStore.Persistence.Repositories.Common;

namespace MovieStore.Persistence.Repositories.Movies
{
    public class MovieRepository(ApplicationDbContext dbContext)
        : GenericRepository<Movie>(dbContext), IMovieRepository
    {
    };
}
