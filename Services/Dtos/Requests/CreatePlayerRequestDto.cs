namespace Services.Dtos.Requests;

public sealed class CreatePlayerRequestDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? CurrentClubId { get; set; }
    public string? PositionName { get; set; }
}
