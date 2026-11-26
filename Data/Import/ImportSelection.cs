namespace Data.Import;

public static class ImportSelection
{
    public const string UkrainianPremierLeague = "UKR1";
    public const string EnglishPremierLeague = "GB1";
    public const string ItalianSerieA = "IT1";
    public const string SpanishLaLiga = "ES1";
    public const string GermanBundesliga = "L1";

    public static readonly HashSet<string> CompetitionIds = new(StringComparer.Ordinal)
    {
        UkrainianPremierLeague, EnglishPremierLeague, ItalianSerieA, SpanishLaLiga, GermanBundesliga
    };

    public static readonly DateOnly MinimumValuationDate = new(2023, 1, 1);
}
