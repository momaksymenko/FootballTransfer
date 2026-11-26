namespace Services.Dtos;

public sealed class PlayerListItemDto
{
    public int PlayerId { get; set; }
    public string FullName { get; set; } = null!;
    public string? ClubName { get; set; }
    public string? PositionName { get; set; }
    public DateOnly? ContractExpirationDate { get; set; }
}
