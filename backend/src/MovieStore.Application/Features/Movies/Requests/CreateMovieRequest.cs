namespace MovieStore.Application.Features.Movies.Requests
{
    public record CreateMovieRequest
    {
        public string Title { get; set; } = null!;
        public Guid GenreId { get; set; }
        public int ReleaseYear { get; set; }
        public int RuntimeMinutes { get; set; }
        public string? PosterUrl { get; set; }
    }
}
