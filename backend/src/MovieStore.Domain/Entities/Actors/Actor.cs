namespace MovieStore.Domain.Entities.Actors
{
    public class Actor
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string? Biography { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Nationality { get; set; }
        public string? PhotoUrl { get; set; }

        private readonly List<MovieActor> movieActors = [];
        public IReadOnlyCollection<MovieActor> MovieActors => movieActors.AsReadOnly();
    }
}
