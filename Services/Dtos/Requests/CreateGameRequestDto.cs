namespace Services.Dtos.Requests;

public sealed class CreateGameRequestDto
{
    public string CompetitionId { get; set; } = null!;
    public DateOnly GameDate { get; set; }
    public int HomeClubId { get; set; }
    public int AwayClubId { get; set; }
    public string? StadiumName { get; set; }
}
