namespace Services.Dtos;

public sealed class PlayerValuationHistoryItemDto
{
    public DateOnly ValuationDate { get; set; }
    public decimal MarketValueInEur { get; set; }
    public string? ClubName { get; set; }
    public string? CompetitionName { get; set; }
}
