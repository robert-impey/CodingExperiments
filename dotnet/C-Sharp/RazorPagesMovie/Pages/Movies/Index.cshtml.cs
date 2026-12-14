using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly MovieContext _context;

        public IndexModel(MovieContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get; set; } = new List<Movie>();
        public SelectList? Genres { get; set; }
        public string? MovieGenre { get; set; }

        public async Task OnGetAsync(string? searchString, string? movieGenre)
        {
            IQueryable<string> genreQuery = from movie in _context.Movie
                                            orderby movie.Genre
                                            select movie.Genre;

            var movies = from movie in _context.Movie
                         select movie;

            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(movie => movie.Title.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(movieGenre))
            {
                movies = movies.Where(movie => movie.Genre == movieGenre);
            }

            Genres = new SelectList(await genreQuery.Distinct().ToArrayAsync());
            Movie = await movies.ToListAsync();
        }
    }
}