
namespace MovieDirectory.Pages.Movies
{
    internal class Actors
    {
        public string Name { get; internal set; }
        public string Character { get; internal set; }
    }
    public class Movie
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<Actor> Actors { get; set; } = new List<Actor>();
        public string Genre { get; internal set; }
        public List<Actor> Actor { get; internal set; }

    }

    public class Actor
    {
        public string Name { get; set; }
        public string Char { get; set; }
        public string Character { get; internal set; }
    }
}