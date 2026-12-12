namespace MovieStore.Application.Features.Movies.DTOs
{
    public sealed record MovieGenreDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string UrlSlug { get; set; }
    }
}
