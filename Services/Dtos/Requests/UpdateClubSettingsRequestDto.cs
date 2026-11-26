namespace Services.Dtos.Requests;

public sealed class UpdateClubSettingsRequestDto
{
    public int ClubId { get; set; }
    public string? CoachName { get; set; }
    public string? StadiumName { get; set; }
}
