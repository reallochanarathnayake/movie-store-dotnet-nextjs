namespace MovieStore.Application.Features.Movies.DTOs
{
    public sealed record MovieDetailsDto
    {
        public Guid Id { get; set; }
        public required string Title { get; init; }
        public required string UrlSlug { get; init; }
        public MovieUserDto User { get; init; } = null!;
        public MovieGenreDto Genre { get; init; } = null!;
        public int ReleaseYear { get; init; }
        public int RuntimeMinutes { get; init; }
        public string? PosterUrl { get; init; }

        public IReadOnlyList<MovieActorDto> Actors { get; init; } = [];
    }
}
