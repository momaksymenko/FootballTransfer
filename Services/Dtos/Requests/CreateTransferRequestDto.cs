namespace Services.Dtos.Requests;

public sealed class CreateTransferRequestDto
{
    public int PlayerId { get; set; }
    public DateOnly TransferDate { get; set; }
    public DateOnly ContractExpirationDate { get; set; }
    public int FromClubId { get; set; }
    public int ToClubId { get; set; }
    public decimal? TransferFee { get; set; }
}
