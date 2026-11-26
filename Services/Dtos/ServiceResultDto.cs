namespace Services.Dtos;

public sealed class ServiceResultDto
{
    public bool IsSuccess { get; set; }
    public List<ValidationErrorDto> Errors { get; set; } = new List<ValidationErrorDto>();
}
