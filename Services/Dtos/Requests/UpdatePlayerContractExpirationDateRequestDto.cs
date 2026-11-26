namespace Services.Dtos.Requests;

public sealed class UpdatePlayerContractExpirationDateRequestDto
{
    public int PlayerId { get; set; }
    public DateOnly ContractExpirationDate { get; set; }
}
