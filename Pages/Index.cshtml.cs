using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bogus;
using MovieStore.Services;
using MovieStore.Data.Records;
using MovieStore.Enums;
namespace MovieStore.Pages
{
    public class IndexModel(MovieGeneratorService _movieService) : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public LocaleEnum Locale { get; set; } = LocaleEnum.en_US;
        public List<Movie> Movies { get; set; } = new List<Movie>();


        public void OnGet()
        {
            Movies = _movieService.GenerateMovies(10000000 , PageNumber , Locale);
        }
    }
}
