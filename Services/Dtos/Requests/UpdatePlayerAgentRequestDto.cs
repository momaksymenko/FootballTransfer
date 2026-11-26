namespace Services.Dtos.Requests;

public sealed class UpdatePlayerAgentRequestDto
{
    public int PlayerId { get; set; }
    public string? AgentName { get; set; }
}
