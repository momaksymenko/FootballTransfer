namespace Services.Dtos.Requests;

public sealed class ChangePlayerPositionRequestDto
{
    public int PlayerId { get; set; }
    public string PositionName { get; set; } = null!;
}
