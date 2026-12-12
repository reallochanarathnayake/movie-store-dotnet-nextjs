namespace MovieStore.Domain.Entities.Movies
{
    public class Genre
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string UrlSlug { get; set; }

        private readonly List<Movie> _movies = [];
        public ICollection<Movie> Movies => _movies.AsReadOnly();
    }
}
