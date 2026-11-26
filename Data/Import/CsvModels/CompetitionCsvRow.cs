using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class CompetitionCsvRow
{
    [Name("competition_id")]
    public string? CompetitionId { get; set; }

    [Name("competition_code")]
    public string? CompetitionCode { get; set; }

    [Name("name")]
    public string? Name { get; set; }

    [Name("sub_type")]
    public string? SubType { get; set; }

    [Name("type")]
    public string? Type { get; set; }

    [Name("country_name")]
    public string? CountryName { get; set; }

    [Name("confederation")]
    public string? Confederation { get; set; }
}
