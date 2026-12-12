namespace MovieStore.Application.Features.Users.DTOs
{
    public sealed record UserDto
    {
        public Guid Id { get; init; }
        public required string DisplayName { get; set; }
        public required string FirstName { get; set; }
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
