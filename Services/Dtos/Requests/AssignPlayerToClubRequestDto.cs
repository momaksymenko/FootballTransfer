namespace Services.Dtos.Requests;

public sealed class AssignPlayerToClubRequestDto
{
    public int ClubId { get; set; }
    public int PlayerId { get; set; }
    public string PositionName { get; set; } = null!;
}
