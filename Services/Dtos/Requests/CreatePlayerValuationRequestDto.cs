namespace Services.Dtos.Requests;

public sealed class CreatePlayerValuationRequestDto
{
    public int PlayerId { get; set; }
    public DateOnly ValuationDate { get; set; }
    public string? CompetitionId { get; set; }
    public decimal MarketValueInEur { get; set; }
}
