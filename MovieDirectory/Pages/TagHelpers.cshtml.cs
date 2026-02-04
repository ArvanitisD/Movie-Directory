using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MovieDirectory.Pages
{
    public class TagHelpersModel : PageModel
    {
        public Movie NewMovie { get; set; } = new Movie();

        public void OnGet()
        {
        }

        public void OnPost()
        {
            
        }
    }

    public class Movie
    {
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
