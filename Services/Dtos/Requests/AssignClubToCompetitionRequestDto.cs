namespace Services.Dtos.Requests;

public sealed class AssignClubToCompetitionRequestDto
{
    public int ClubId { get; set; }
    public string CompetitionId { get; set; } = null!;
}
