using MovieStore.Domain.Entities.Movies;

namespace MovieStore.Domain.Entities.Actors
{
    public class MovieActor
    {
        public Guid ActorId { get; set; }
        public Actor Actor { get; set; } = null!;

        public Guid MovieId { get; set; }
        public Movie Movie { get; set; } = null!;

        public string? CharacterName { get; set; }
        public int SortOrder { get; set; }
    }
}
