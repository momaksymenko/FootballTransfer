namespace Services.Dtos.Requests;

public sealed class CreateClubRequestDto
{
    public string? ClubCode { get; set; }
    public string Name { get; set; } = null!;
    public string? StadiumName { get; set; }
    public string? CoachName { get; set; }
}
