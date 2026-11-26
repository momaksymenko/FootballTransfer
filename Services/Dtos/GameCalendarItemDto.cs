namespace Services.Dtos;

public sealed class GameCalendarItemDto
{
    public int GameId { get; set; }
    public DateOnly? GameDate { get; set; }
    public string HomeClubName { get; set; } = null!;
    public string AwayClubName { get; set; } = null!;
    public string? StadiumName { get; set; }
    public string CompetitionName { get; set; } = null!;
}
