using CsvHelper.Configuration.Attributes;
namespace Data.Import.CsvModels;

public sealed class PlayerCsvRow
{
    [Name("player_id")]
    public string? PlayerId { get; set; }

    [Name("first_name")]
    public string? FirstName { get; set; }

    [Name("last_name")]
    public string? LastName { get; set; }

    [Name("current_club_id")]
    public string? CurrentClubId { get; set; }

    [Name("position")]
    public string? Position { get; set; }

    [Name("sub_position")]
    public string? SubPosition { get; set; }

    [Name("foot")]
    public string? Foot { get; set; }

    [Name("height_in_cm")]
    public string? HeightInCm { get; set; }

    [Name("date_of_birth")]
    public string? DateOfBirth { get; set; }

    [Name("contract_expiration_date")]
    public string? ContractExpirationDate { get; set; }

    [Name("agent_name")]
    public string? AgentName { get; set; }
}
