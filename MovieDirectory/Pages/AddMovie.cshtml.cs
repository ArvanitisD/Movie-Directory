using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectory.Pages.Services;
using static MovieDirectory.Pages.IndexModel;

namespace MovieDirectory.Pages
{
    public class AddMovieModel : PageModel
    {
        readonly MovieService _movieService;
        private static readonly Movie movie = new()
        {
            Title = string.Empty,
            Genre = string.Empty
        };

        public AddMovieModel(MovieService movieService)
        {
            _movieService = movieService;
        }
        [BindProperty]
        public Movie NewMovie { get; set; } = movie;

        public IActionResult OnPost()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }
            // Here , you would typically save the new movie to a database or a service.
            _movieService.Movies.Add(NewMovie);

            return RedirectToPage("/Index");

        }
        public void OnGet()
        {
        }
    }
}
