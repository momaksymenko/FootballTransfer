namespace Services.Dtos;

public sealed class CompetitionClubListItemDto
{
    public int ClubId { get; set; }
    public string ClubName { get; set; } = null!;
    public string? StadiumName { get; set; }
    public string? CoachName { get; set; }
    public int PlayerCount { get; set; }
}
