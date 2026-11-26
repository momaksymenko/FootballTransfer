namespace Services.Dtos;

public sealed class ClubManagementDto
{
    public int ClubId { get; set; }
    public string Name { get; set; } = null!;
    public string? CompetitionName { get; set; }
    public string? CoachName { get; set; }
    public string? StadiumName { get; set; }
    public List<ClubSquadItemDto> Squad { get; set; } = new List<ClubSquadItemDto>();
    public List<PositionCountDto> PositionCounts { get; set; } = new List<PositionCountDto>();
}
