using Bogus;
using System.Text.Json;
using MovieStore.Data.Records;
using MovieStore.Enums;
namespace MovieStore.Services
{
    public class MovieGeneratorService
    {

        const int CLIP_COUNT = 4;

        public List<Movie> GenerateMovies(int seed , int page, LocaleEnum loc)
        {


            // loading localization
            var data = Load(loc);

            string[] taglines = data.TagLines.ToArray();
            string[] genres = data.Genres.ToArray();



            string[] filters = { "none", "sepia(0.5)", "hue-rotate(25deg)", "contrast(1.3)", "saturate(1.6)" };
            string[] animations = { "fade", "left", "bottom", "typing", "blur", "zoom" };
            string[] transitions = { "fade", "slide", "wipe", "zoom" };
            


            int[] agelimits = { 3, 6, 8, 10, 12, 14, 16, 18, 21 };





            List<Movie> movies = new List<Movie>();
            var f = new Faker(loc.ToString()) { Random = new Randomizer(seed + page) };


            var patterns = new Func<string>[]
            {
                () => $"The {f.Hacker.Adjective()} {f.Hacker.Noun()}",
                () => $"{Capitalize(f.Hacker.IngVerb())} {f.Address.City()}",
                () => $"{f.Name.FirstName()}'s {f.Hacker.Noun()}",
                () => $"The {f.Commerce.Color()} {f.Name.LastName()}",
                () => $"{f.Address.City()}: The {f.Hacker.Noun()}",
                () => f.Address.City(),
                () => f.Commerce.Product(),
                () => f.Commerce.Product() + " " + f.Commerce.ProductAdjective(),
            };

            var episodePatterns = new Func<string>[]
            {
                () => $"The {f.Hacker.Noun()}",
                () => $"Return to {f.Address.City()}",
                () => $"{f.Name.FirstName()}'s {f.Hacker.Noun()}",
                () => $"{Capitalize(f.Hacker.IngVerb())} {f.Name.LastName()}",
                () => $"The {f.Commerce.Color()} {f.Hacker.Noun()}",
                () => $"A {f.Commerce.ProductAdjective()} {f.Hacker.Noun()}"
            };

            for (int i = (page*10)-10; i < page*10; i++)
            {
                string title = f.PickRandom(patterns)();

                var (min, max) = f.Random.WeightedRandom(
                    new[] { (1990, 2009), (2010, 2026) },
                    new[] { 0.15f, 0.85f });

                string? top = f.Random.WeightedRandom(
                    new[] {null, "Top 100", "Top 10", "Top 1" },
                    new[] {0.9189f,0.08f , 0.001f ,0.0001f}
                    );

                List<Season>? seasons = null;

                if (f.Random.Bool(0.1f))
                {
                    Console.WriteLine("season is created");
                    seasons = f.Make(f.Random.Int(1, 6), (i) => new Season(
                        i,
                        f.Make(f.Random.Int(5,10) , (i) => new Episode(
                            i,
                            f.PickRandom(episodePatterns)()
                        )).ToList()
                    )).ToList();
                }

                List<Actor> actors = f.Make(f.Random.Int(1, 5), () => new Actor(
                        f.Name.FullName()
                )).ToList();


                List<Review> reviews = f.Make(f.Random.Int(0, 6), () => new Review(
                    f.Rant.Review("movie"),
                    f.Name.FullName(),
                    f.Company.CompanyName()
                )).ToList();

                List<string> text = new List<string>()
                {
                    actors[f.Random.Int(0 , actors.Count-1)].FullName,
                    f.PickRandom(taglines),
                    title
                };


                List<Trailer> trailers = f.Make(3, (i) => new Trailer(
                    $"/clips/{f.Random.Int(0, CLIP_COUNT)}.mp4",
                    f.Random.Double(1.0, 1.5),
                    f.Random.Double(0.8, 1.5),
                    f.PickRandom(filters),
                    text[i - 1],
                    f.PickRandom(animations),
                    f.PickRandom(transitions)
                )).ToList();

                Movie m = new Movie(
                    i + 1,
                    title,
                    f.PickRandom(genres),
                    actors,
                    f.Name.FullName(),
                    f.Random.Int(min, max),
                    f.Random.Int(60, 180),
                    f.Random.Int(0, 32),
                    f.PickRandom(agelimits),
                    top,
                    reviews,
                    trailers,
                    seasons
                );

                movies.Add(m);
            }

            return movies;
            
        }

        private LocaleData Load(LocaleEnum loc)
        {
            var path = Path.Combine("Data","Localization", $"{loc}.json");

            return JsonSerializer.Deserialize<LocaleData>(
                File.ReadAllText(path),
                new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }




        private static string Capitalize(string s)
        {
            return string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
        }
    }
    
}
