namespace Services.Dtos;

public sealed class CompetitionDetailsDto
{
    public string CompetitionId { get; set; } = null!;
    public string? CompetitionCode { get; set; }
    public string Name { get; set; } = null!;
    public string? CountryName { get; set; }
    public string? Type { get; set; }
    public List<CompetitionClubListItemDto> Clubs { get; set; } = new List<CompetitionClubListItemDto>();
}
