namespace Services.Dtos.Requests;

public sealed class CreateCompetitionRequestDto
{
    public string CompetitionId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? CountryName { get; set; }
    public string? Type { get; set; }
}
