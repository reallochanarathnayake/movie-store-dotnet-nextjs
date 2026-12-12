namespace MovieStore.Application.Features.Movies.DTOs
{
    public sealed record MovieActorDto
    {
        public Guid Id { get; set; }
        public required string FullName { get; set; }
        public string? Nationality { get; set; }
        public string? PhotoUrl { get; set; }
    }
}
