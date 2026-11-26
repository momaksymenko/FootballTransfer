namespace Services.Dtos;

public sealed class PlayerManagementDto
{
    public int PlayerId { get; set; }
    public string FullName { get; set; } = null!;
    public string? ClubName { get; set; }
    public string? PositionName { get; set; }
    public string? SubPosition { get; set; }
    public string? Foot { get; set; }
    public int? HeightInCm { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? AgentName { get; set; }
    public DateOnly? ContractExpirationDate { get; set; }
    public List<PlayerValuationHistoryItemDto> ValuationHistory { get; set; } = new List<PlayerValuationHistoryItemDto>();
}
