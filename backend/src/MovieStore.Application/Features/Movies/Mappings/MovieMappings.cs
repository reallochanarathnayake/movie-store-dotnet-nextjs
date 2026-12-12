using MovieStore.Application.Common.Utilities;
using MovieStore.Application.Features.Movies.DTOs;
using MovieStore.Application.Features.Movies.Requests;
using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Application.Features.Movies.Mappings
{
    public static class MovieMappings
    {
        public static Movie ToEntity(this CreateMovieRequest request, Guid UserId)
        {
            return Movie.Create(new()
            {
                Title = request.Title,
                UrlSlug = SlugGenerator.GenerateSlug(request.Title),
                GenreId = request.GenreId,
                UserId = UserId,
                PosterUrl = request.PosterUrl,
                ReleaseYear = request.ReleaseYear,
                RuntimeMinutes = request.RuntimeMinutes
            });
        }

        public static MovieDto ToDto(this Movie entity)
        {
            return new MovieDto
            {
                Id = entity.Id,
                Title = entity.Title,
                UrlSlug = entity.UrlSlug,
                ReleaseYear = entity.ReleaseYear,
                RuntimeMinutes = entity.RuntimeMinutes,
                PosterUrl = entity.PosterUrl
            };
        }
    }
}
