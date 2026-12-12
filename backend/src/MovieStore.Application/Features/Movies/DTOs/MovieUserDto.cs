namespace MovieStore.Application.Features.Movies.DTOs
{
    public sealed record MovieUserDto
    {
        public Guid Id { get; set; }
        public required string DisplayName { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
