public class Movie
{
    public string Title { get; set; }
    public string Description { get; set; }
    public List<Actor> Actors { get; set; } // Add this property

    public Movie()
    {
        Actors = new List<Actor>();
    }
}

public class Actor
{
    public string Name { get; set; }
    public string Char { get; set; }
}