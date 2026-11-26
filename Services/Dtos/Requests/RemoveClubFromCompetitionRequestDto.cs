namespace Services.Dtos.Requests;

public sealed class RemoveClubFromCompetitionRequestDto
{
    public int ClubId { get; set; }
    public string CompetitionId { get; set; } = null!;
}
