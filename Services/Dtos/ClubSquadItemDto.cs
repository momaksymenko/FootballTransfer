namespace Services.Dtos;

public sealed class ClubSquadItemDto
{
    public int PlayerId { get; set; }
    public string FullName { get; set; } = null!;
    public string? PositionName { get; set; }
    public DateOnly? ContractExpirationDate { get; set; }
}
