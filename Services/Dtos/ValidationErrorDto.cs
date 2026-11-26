namespace Services.Dtos;

public sealed class ValidationErrorDto
{
    public string FieldName { get; set; } = null!;
    public string Message { get; set; } = null!;
}
