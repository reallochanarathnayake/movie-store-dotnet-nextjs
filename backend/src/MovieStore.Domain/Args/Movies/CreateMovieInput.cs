namespace MovieStore.Domain.Args.Movies
{
    public sealed record CreateMovieInput
    {
        public required string Title { get; init; }
        public string UrlSlug { get; init; } = null!;
        public Guid GenreId { get; init; }
        public Guid UserId { get; init; }
        public int ReleaseYear { get; init; }
        public int RuntimeMinutes { get; init; }
        public string? PosterUrl { get; init; }
    }
}
