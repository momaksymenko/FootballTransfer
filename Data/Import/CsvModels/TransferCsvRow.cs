using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class TransferCsvRow
{
    [Name("player_id")]
    public string? PlayerId { get; set; }

    [Name("transfer_date")]
    public string? TransferDate { get; set; }

    [Name("transfer_season")]
    public string? TransferSeason { get; set; }

    [Name("from_club_id")]
    public string? FromClubId { get; set; }

    [Name("to_club_id")]
    public string? ToClubId { get; set; }

    [Name("transfer_fee")]
    public string? TransferFee { get; set; }
}
