using Microsoft.EntityFrameworkCore;
using MovieStore.Application.Abstractions.Persistence.Movies;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Domain.Entities.Movies;
using MovieStore.Persistence.Data;
using MovieStore.Persistence.Repositories.Common;

namespace MovieStore.Persistence.Repositories.Movies
{
    public class MovieRepository(ApplicationDbContext dbContext)
        : GenericRepository<Movie>(dbContext), IMovieRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        // Retrieves list of movies with their published users
        public async Task<IReadOnlyCollection<MovieListItemDto>> GetAllWithUserAsync(
            CancellationToken cancellationToken)
        {
            return await _dbContext.Movies
                .AsNoTracking()
                .Select(m => new MovieListItemDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    UrlSlug = m.UrlSlug,
                    ReleaseYear = m.ReleaseYear,
                    PosterUrl = m.PosterUrl,
                    RuntimeMinutes = m.RuntimeMinutes,
                    UserName = m.User.DisplayName
                })
                .ToListAsync(cancellationToken);

            /*
                SELECT
                    m.title,
                    m.url_slug,
                    m.release_year,
                    m.runtime_minutes,
                    u.display_name
                FROM movies AS m
                INNER JOIN user_profiles as u
                    ON m.user_id = u.id;
             */
        }

        public async Task<MovieDetailsDto?> GetDetailsBySlug(
            string slug, CancellationToken cancellationToken)
        {
            return await _dbContext.Movies
                .AsNoTracking()
                .Where(m => m.UrlSlug == slug)
                .Select(m => new MovieDetailsDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    UrlSlug = m.UrlSlug,
                    ReleaseYear = m.ReleaseYear,
                    RuntimeMinutes = m.RuntimeMinutes,
                    PosterUrl = m.PosterUrl,
                    User = new MovieUserDto
                    {
                        Id = m.User.Id,
                        AvatarUrl = m.User.AvatarUrl,
                        DisplayName = m.User.DisplayName
                    },
                    Genre = new MovieGenreDto
                    {
                        Id = m.Genre.Id,
                        Name = m.Genre.Name,
                        UrlSlug = m.Genre.UrlSlug
                    },
                    Actors = m.Actors
                        .Select(ma => new MovieActorDto
                        {
                            Id = ma.Actor.Id,
                            FullName = ma.Actor.FullName,
                            Nationality = ma.Actor.Nationality,
                            PhotoUrl = ma.Actor.PhotoUrl,
                        })
                        .ToList()
                }).FirstOrDefaultAsync(cancellationToken);

            /*
                SELECT
                    m.id,
                    m.title,
                    m.url_slug,
                    m.release_year,
                    m.runtime_minutes,
                    u.id,
                    u.display_name,
                    u.avatar_url,
                    g.id,
                    g.name,
                    g.url_slug,
                    a.id,
                    a.full_name,
                    a.nationality,
                    a.photo_url
                FROM movies AS m
                INNER JOIN user_profiles AS u
                    ON m.user_id = u.id
                INNER JOIN genres AS g
                    ON m.genre_id = g.id
                LEFT JOIN movie_actors AS ma
                    ON m.id = ma.movie_id
                LEFT JOIN actors AS a
                    ON ma.actor_id = a.id;
                WHERE m.url_slug = ${slug}
             */
        }
    };
}
