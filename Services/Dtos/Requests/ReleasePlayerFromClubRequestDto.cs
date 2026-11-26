namespace Services.Dtos.Requests;

public sealed class ReleasePlayerFromClubRequestDto
{
    public int ClubId { get; set; }
    public int PlayerId { get; set; }
}
