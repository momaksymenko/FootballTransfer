namespace Services.Dtos;

public sealed class ClubListItemDto
{
    public int ClubId { get; set; }
    public string? ClubCode { get; set; }
    public string Name { get; set; } = null!;
    public string? CompetitionName { get; set; }
    public string? StadiumName { get; set; }
    public string? CoachName { get; set; }
}
