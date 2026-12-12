using MovieStore.Application.Abstractions.Persistence.Common;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Application.Abstractions.Persistence.Movies
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
    }
}
