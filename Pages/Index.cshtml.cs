using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bogus;
using MovieStore.Services;
using MovieStore.Data.Records;
using MovieStore.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
namespace MovieStore.Pages
{
    public class IndexModel(MovieGeneratorService _movieService) : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public long Seed { get; set; } = 1123525;

        [BindProperty(SupportsGet = true)]
        public string ViewMode { get; set; } = "table";


        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public List<SelectListItem> Locales { get; set; } = [new SelectListItem("English(US)" , "en_US")];

        [BindProperty(SupportsGet =true)]
        public string Locale { get; set; } = "en_US,English(US)";

        [BindProperty(SupportsGet = true)]
        public double Likes { get; set; } = 5;

        [BindProperty(SupportsGet = true)]
        public double Reviews { get; set; } = 3;




        public List<Movie> Movies { get; set; } = new List<Movie>();


        public void OnGet()
        {
            
            string path = Path.Combine("Data", "Localization");
            Locales = Directory.EnumerateFiles(path, "*.json")
                .Select(f => new SelectListItem(Path.GetFileNameWithoutExtension(f).Split(",")[1], Path.GetFileNameWithoutExtension(f)))
                .ToList();
            if (!Locales.Any(l => l.Value == Locale))
                Locale = "en_US";
            // server side check
            PageNumber = Math.Max(1, PageNumber);
            Likes = Math.Clamp(Likes, 0, 10);
            Reviews = Math.Clamp(Reviews, 0, 10);

            Movies = _movieService.GenerateMovies(Seed , PageNumber , Locale , Likes , Reviews);
        }

        public PartialViewResult OnGetGallery()
        {
            OnGet();
            return Partial("_MovieList", Movies);
        }
    }
}
