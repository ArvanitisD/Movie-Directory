using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectory.Pages.Movies;
using MovieDirectory.Pages.Services;
using System.Dynamic;
using System.Reflection;

namespace MovieDirectory.Pages
{
    public class IndexModel : PageModel
    {
        public List<Movie> Movies { get; set; } 

        private readonly MovieService _movieService;

        public IndexModel(MovieService movieService)
        {
            _movieService = movieService;
        }

        public MovieService Get_movieService()
        {
            return _movieService;
        }

        public void OnGet(MovieService _movieService)
        {
            Movies = _movieService.Movies;

            Movies = new List<Movie>
            {
                new Movie { Title = "Inception", Year = 2010, Rating = 8.8, Genre = "Sci-Fi" },
                new Movie { Title = "Interstellar", Year = 2014, Rating = 8.6, Genre = "Sci-Fi" },
                new Movie { Title = "The Matrix", Year = 1999, Rating = 8.7, Genre = "Action" }
            };
        }
    }
}