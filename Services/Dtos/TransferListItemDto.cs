namespace Services.Dtos;

public sealed class TransferListItemDto
{
    public int TransferId { get; set; }
    public DateOnly TransferDate { get; set; }
    public string PlayerName { get; set; } = null!;
    public string FromClubName { get; set; } = null!;
    public string ToClubName { get; set; } = null!;
    public decimal? TransferFee { get; set; }
}
