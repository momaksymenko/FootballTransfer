using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class ClubCsvRow
{
    [Name("club_id")]
    public string? ClubId { get; set; }

    [Name("club_code")]
    public string? ClubCode { get; set; }

    [Name("name")]
    public string? Name { get; set; }

    [Name("domestic_competition_id")]
    public string? DomesticCompetitionId { get; set; }

    [Name("stadium_name")]
    public string? StadiumName { get; set; }

    [Name("stadium_seats")]
    public string? StadiumSeats { get; set; }

    [Name("coach_name")]
    public string? CoachName { get; set; }
}
