using Bogus;
using MovieStore.Data.Records;
using MovieStore.Enums;
using MovieStore.Utils;
using System.Data;
using System.Drawing;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MovieStore.Services
{
    public class MovieGeneratorService
    {

        const int CLIP_COUNT = 4;
        const int MUSIC_COUNT = 11;

        public List<Movie> GenerateMovies(long seed , int page, string loc, double likeDouble, double reviewDouble)
        {


            // loading localization
            var data = Load(loc);


            // storing all loaded datat from JSON
            string[] taglines = data.TagLines.ToArray();
            string[] genres = data.Genres.ToArray();
            string[] descriptionStarts = data.descriptionStarts.ToArray();
            string[] descriptionEvents = data.descriptionEvents.ToArray();
            string[] descriptionsEndings = data.descriptionEndings.ToArray();
            string[] titlePatterns = data.titlePatterns.ToArray();
            string[] episodePatterns = data.episodePatterns.ToArray();


            // storing loaded french data from JSON
            string[] nouns = data.nouns?.ToArray() ?? [];
            string[] adjectives = data.adjectives?.ToArray() ?? [];
            string[] ingVerbs = data.ingVerbs?.ToArray() ?? [];
            string[] colors = data.colors?.ToArray() ?? [];
            string[] productAdjectives = data.productAdjectives?.ToArray() ?? [];
            string[] products = data.products?.ToArray() ?? [];
            string[] reviewStarts = data.reviewStarts?.ToArray() ?? [];
            string[] reviewMiddles = data.reviewMiddles?.ToArray() ?? [];
            string[] reviewEndings = data.reviewEndings?.ToArray() ?? [];

            // defining all animations , filters and transitinos for trailers
            string[] filters =
            {
                "none",
                "sepia(0.8)",
                "grayscale(1)",
                "grayscale(1) contrast(1.4)",
                "hue-rotate(45deg)",
                "hue-rotate(180deg)",
                "hue-rotate(-30deg) saturate(1.4)",
                "contrast(1.5)",
                "saturate(2)",
                "saturate(0.5)",
                "brightness(0.7) contrast(1.3)",
                "brightness(1.2) saturate(1.3)",
                "sepia(0.4) contrast(1.2) brightness(0.9)",
                "sepia(0.3) saturate(1.8)",
                "hue-rotate(15deg) contrast(1.2) brightness(0.85)",
                "invert(0.1) contrast(1.2)" 
            };

            string[] transitions =
            {
                "fade", "slide", "wipe", "zoom",
                "slideLeft", "slideUp", "slideDown", "wipeDown",
                "circle", "diamond", "curtain", "spin", "flip", "blur", "flash"
            };
            string[] animations = { "fade", "left", "bottom", "typing", "blur", "zoom" };


            int[] agelimits = { 3, 6, 8, 10, 12, 14, 16, 18, 21 };




            string locLang = loc.Split(",")[0];
            List<Movie> movies = new List<Movie>();
            ulong userSeed = SeedUtils.Mix((ulong)seed);
            var f = new Faker(locLang);

            // separate fakes to generate reviews separately
            // because they can be any artibtrary number
            var fReviews = new Faker(locLang);


            // generating movies
            for (int i = (page*10)-10; i < page*10; i++)
            {
                ulong movieSeed = SeedUtils.Mix(userSeed + (ulong)i);
                f.Random = new LongRandomizer(movieSeed);
                fReviews.Random = new LongRandomizer(SeedUtils.Mix(movieSeed + (ulong)i));

                string title = Fill(f.PickRandom(data.titlePatterns));

                var (min, max) = f.Random.WeightedRandom(
                    new[] { (1990, 2009), (2010, 2026) },
                    new[] { 0.15f, 0.85f });

                string? top = f.Random.WeightedRandom(
                    new[] {null, "Top 100", "Top 10", "Top 1" },
                    new[] {0.9189f,0.08f , 0.001f ,0.0001f}
                    );

                string description = f.PickRandom(descriptionStarts) + " " + f.PickRandom(descriptionEvents) + " " + f.PickRandom(descriptionsEndings);

                List<Season>? seasons = null;

                if (f.Random.Bool(0.1f))
                {
                    seasons = f.Make(f.Random.Int(1, 6), (i) => new Season(
                        i,
                        f.Make(f.Random.Int(5,10) , (i) => new Episode(
                            i,
                            Fill(f.PickRandom(data.episodePatterns))
                        )).ToList()
                    )).ToList();
                }

                List<Actor> actors = f.Make(f.Random.Int(1, 5), () => new Actor(
                        f.Name.FullName()
                )).ToList();

                List<Review> reviews = fReviews.Make((int)reviewDouble + GetCount(fReviews , reviewDouble), () => new Review(
                    // if localization is french then user json deserialized strings
                    (loc != "en_US,English(US)" ? $"{fReviews.PickRandom(reviewStarts)} {fReviews.PickRandom(reviewMiddles)} {fReviews.PickRandom(reviewEndings)}"
                                            : fReviews.Rant.Review()),
                    fReviews.Name.FullName(),
                    fReviews.Company.CompanyName()
                )).ToList();


                List<string> text = new List<string>()
                {
                    actors[f.Random.Int(0 , actors.Count-1)].FullName,
                    f.PickRandom(taglines),
                    title
                };


                List<Trailer> trailers = f.Random.Shuffle(Enumerable.Range(1 , CLIP_COUNT))
                    .Take(3).Select( (n,i) => new Trailer(
                    $"/clips/{n}.mp4",
                    f.Random.Double(1.0, 1.5),
                    f.Random.Double(0.8, 1.5),
                    f.PickRandom(filters),
                    text[i],
                    f.PickRandom(animations),
                    f.PickRandom(transitions)
                )).ToList();

                Movie m = new Movie(
                    i + 1,
                    title,
                    description,
                    f.PickRandom(genres),
                    actors,
                    f.Name.FullName(),
                    f.Random.Int(min, max),
                    f.Random.Int(60, 180),
                    (int)likeDouble + GetCount(f, likeDouble),
                    f.PickRandom(agelimits),
                    top,
                    reviews,
                    trailers,
                    seasons,
                    $"/music/{f.Random.Int(1,MUSIC_COUNT)}.mp3"
                );

                movies.Add(m);
            }

            // use the JSON word list if the language has one , otherwise use func that has been given
            string Word(string[] list, Func<string> bogus) => list.Length > 0 ? f.PickRandom(list) : bogus();

            string Fill(string template) => Capitalize(Regex.Replace(template, @"\{(\w+)\}", m => m.Groups[1].Value switch
            {
                "noun" => Word(nouns, () => f.Hacker.Noun()),
                "adjective" => Word(adjectives, () => f.Hacker.Adjective()),
                "ingVerb" => Word(ingVerbs, () => f.Hacker.IngVerb()),
                "color" => Word(colors, () => f.Commerce.Color()),
                "product" => Word(products, () => f.Commerce.Product()),
                "productAdjective" => Word(productAdjectives, () => f.Commerce.ProductAdjective()),
                "city" => f.Address.City(),
                "firstName" => f.Name.FirstName(),
                "lastName" => f.Name.LastName(),
                _ => m.Value
            }));


            return movies;
            
        }



        




        private LocaleData Load(string loc)
        {
            var path = Path.Combine("Data","Localization", $"{loc}.json");

            return JsonSerializer.Deserialize<LocaleData>(
                File.ReadAllText(path),
                new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }


        private int GetCount(Faker f , double average)
        {
            int whole = (int)average;
            // likes - whole is our uniform probability 
            // if the value is inside our interval [0.0 , likes-whole]
            // then it has the probability (likes-whole) * 10 %
            return f.Random.Double() < average - whole ? 1 : 0;
        }



        private static string Capitalize(string s)
        {
            return string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
        }
    }
    
}
