using static MovieDirectory.Pages.IndexModel;

namespace MovieDirectory.Pages.Services
{
    public class MovieService 
    {
        public List<Movie> Movies { get; }
        public MovieService()
        {
            Movies = new List<Movie> 
            {
                new Movie { Title = "Inception", Year = 2010, Rating = 8.8, Genre = "Sci-Fi" },
                new Movie { Title = "Interstellar", Year = 2014, Rating = 8.6, Genre = "Sci-Fi" }, 
                new Movie { Title = "The Matrix", Year = 1999, Rating = 8.7, Genre = "Action" },
                new Movie { Title = "The Dark Knight", Year = 2008, Rating = 9.0, Genre = "Action" },
                new Movie { Title = "Memento", Year = 2000, Rating = 8.4, Genre = "Thriller" },
                new Movie { Title = "Dune", Year = 2021, Rating = 8.0, Genre = "Sci-Fi" },
                new Movie { Title = "Avatar", Year = 2009, Rating = 7.8, Genre = "Sci-Fi" },
                new Movie { Title = "Gladiator", Year = 2000, Rating = 8.5, Genre = "Drama" },
                new Movie { Title = "The Prestige", Year = 2006, Rating = 8.5, Genre = "Drama" },
                new Movie { Title = "Tenet", Year = 2020, Rating = 7.4, Genre = "Sci-Fi" } 
            };
        }        
    }
}
