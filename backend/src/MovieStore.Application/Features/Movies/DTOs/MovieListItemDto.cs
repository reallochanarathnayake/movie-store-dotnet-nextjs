namespace MovieStore.Application.Features.Movies.DTOs
{
    public sealed record MovieListItemDto
    {
        public Guid Id { get; init; }
        public required string Title { get; init; }
        public required string UrlSlug { get; init; }
        public string UserName { get; init; } = null!;
        public int ReleaseYear { get; init; }
        public int RuntimeMinutes { get; init; }
        public string? PosterUrl { get; init; }
    }
}
