namespace MovieStore.Data.Records
{
    public record Movie(long Index, string Title, string Description, string Genre, List<Actor> Actors, string Director, int ReleaseYear, int Minutes, int Likes, int AgeLimit, string? Top, List<Review>? Reviews, List<Trailer>? TrailerClips, List<Season>? Seasons, string Music);

    public record Review(string Description, string FullName, string CompanyName);

    public record Trailer(string Video, double Zoom, double Speed, string Filter, string Text, string Animation, string Transition);

    public record Season(int Number, List<Episode> Episodes);

    public record Episode(int Number, string Name);

    public record Actor(string FullName);




    // record for desirialization 
    public record LocaleData(string[] Genres, string[] TagLines, string[] descriptionStarts , string[] descriptionEvents , string[] descriptionEndings, string[] nouns , string[] adjectives, string[] ingVerbs, string[] colors ,string[] products, string[] productAdjectives, string[] reviewStarts, string[] reviewMiddles , string[] reviewEndings, string[] titlePatterns , string[] episodePatterns);
}
