using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class GameCsvRow
{
    [Name("game_id")]
    public string? GameId { get; set; }

    [Name("competition_id")]
    public string? CompetitionId { get; set; }

    [Name("season")]
    public string? Season { get; set; }

    [Name("round")]
    public string? Round { get; set; }

    [Name("date")]
    public string? Date { get; set; }

    [Name("home_club_id")]
    public string? HomeClubId { get; set; }

    [Name("away_club_id")]
    public string? AwayClubId { get; set; }

    [Name("home_club_position")]
    public string? HomeClubPosition { get; set; }

    [Name("away_club_position")]
    public string? AwayClubPosition { get; set; }

    [Name("stadium")]
    public string? Stadium { get; set; }
}
