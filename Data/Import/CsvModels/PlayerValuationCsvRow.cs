using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class PlayerValuationCsvRow
{
    [Name("player_id")]
    public string? PlayerId { get; set; }

    [Name("date")]
    public string? Date { get; set; }

    [Name("market_value_in_eur")]
    public string? MarketValueInEur { get; set; }

    [Name("current_club_id")]
    public string? CurrentClubId { get; set; }

    [Name("player_club_domestic_competition_id")]
    public string? CompetitionId { get; set; }
}
