namespace Services.Dtos;

public sealed class CompetitionListItemDto
{
    public string CompetitionId { get; set; } = null!;
    public string? CompetitionCode { get; set; }
    public string Name { get; set; } = null!;
    public string? CountryName { get; set; }
    public int ClubCount { get; set; }
}
