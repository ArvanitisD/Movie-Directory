using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectory.Pages.Services;
using System.Collections.Generic;
using static MovieDirectory.Pages.IndexModel;

namespace MovieDirectory.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        public Movie? Movie { get; set; }
        public List<Actor> Actors { get; set; } = new List<Actor>();

        private readonly MovieService _movieService;
        private readonly object movie;

        public DetailsModel(MovieService movieService)
        {
            _movieService = movieService;
        }
        public void OnGet(int id)
        {
            var movies = new List<Movie>
            {
                new Movie
                {
                    Title = "Inception",
                    Genre = "Science Fiction",
                    Description = "Inception (2010) is a science fiction action film directed by Christopher Nolan that follows Dom Cobb, a professional thief who steals secrets by entering people’s dreams. He is offered a final mission that could clear his criminal record: instead of stealing an idea, he must plant one in a person’s mind. To do this, Cobb and his team travel through multiple layers of dreams, where time and reality work differently. As the mission becomes more dangerous, Cobb is forced to face his past and his guilt, while the line between dream and reality becomes increasingly unclear.\r\n",
                    Actors = new List<Actor>
                    {
                        new Actor { Name = "Leonardo DiCaprio", Character = "Dom Cobb" },
                        new Actor { Name = "Joseph Gordon-Levitt", Character = "Arthur" },
                        new Actor { Name = "Elliot Page", Character = "Ariadne" },
                        new Actor { Name = "Tom Hardy", Character = "Eames" },
                        new Actor { Name = "Ken Watanabe", Character = "Saito" },
                        new Actor { Name = "Cillian Murphy", Character = "Robert Fischer" },
                        new Actor { Name = "Michael Caine", Character = "Professor Stephen Miles" },
                        new Actor { Name = "Marion Cotillard", Character = "Mal Cobb" }
                    },
                },
                new Movie
                {
                    Title = "Interstellar",
                    Genre = "Adventure",
                    Description = "Interstellar (2014) is a science fiction drama directed by Christopher Nolan that follows a group of astronauts who travel through a wormhole near Saturn in search of a new home for humanity, as Earth is slowly becoming uninhabitable. The mission is led by Cooper, a former pilot and engineer, who must leave his children behind to save the human race. As the team explores distant planets where time works differently, they face impossible choices, extreme conditions, and the emotional cost of being separated from the people they love. The film explores survival, time, space, and the power of human connection.\r\n",
                    Actors = new List<Actor>
                    {
                        new Actor { Name = "Matthew McConaughey", Character = "Joseph Cooper" },
                        new Actor { Name = "Anne Hathaway", Character = "Dr. Amelia Brand" },
                        new Actor { Name = "Jessica Chastain", Character = "Murphy Cooper (adult)" },
                        new Actor { Name = "Mackenzie Foy", Character = "Murphy Cooper (young)" },
                        new Actor { Name = "Michael Caine", Character = "Professor John Brand" },
                        new Actor { Name = "Matt Damon", Character = "Dr. Mann" },
                        new Actor { Name = "Casey Affleck", Character = "Tom Cooper (adult)" },
                        new Actor { Name = "Wes Bentley", Character = "Doyle" }

                    },
                },
                new Movie
                {
                    Title = "The Matrix",
                    Genre = "Action",
                    Description = "The Matrix (1999) is a science fiction action film directed by the Wachowskis that follows Thomas Anderson, a computer programmer who lives a double life as the hacker “Neo.” He discovers that the world he knows is actually a simulated reality created by intelligent machines to control humanity. After meeting Morpheus and Trinity, Neo joins a group of rebels fighting to free the human race. As he begins to understand his true role, he must choose between illusion and reality and face the system that controls everything.",
                    Actors = new List<Actor>
                    {
                        new Actor { Name = "Keanu Reeves", Character = "Neo" },
                        new Actor { Name = "Laurence Fishburne", Character = "Morpheus" },
                        new Actor { Name = "Carrie-Anne Moss", Character = "Trinity" },
                        new Actor { Name = "Hugo Weaving", Character = "Agent Smith" },
                        new Actor { Name = "Joe Pantoliano", Character = "Cypher" },
                        new Actor { Name = "Gloria Foster", Character = "The Oracle" },
                        new Actor { Name = "Marcus Chong", Character = "Tank" },
                        new Actor { Name = "Paul Goddard", Character = "Agent Brown" },
                    },
                }
            };
            if (id >= 0 && id < movies.Count)
            {
                Movie = movies[id];
                Actors = movies[id].Actors;
            }
        }
    }
}
