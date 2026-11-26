using Services.Dtos;

namespace Services.Implementations;

internal static class ServiceResultFactory
{
    public static ServiceResultDto Success()
    {
        return new ServiceResultDto
        {
            IsSuccess = true
        };
    }

    public static ServiceResultDto Failure(string fieldName, string message)
    {
        return new ServiceResultDto
        {
            IsSuccess = false,
            Errors =
            [
                new ValidationErrorDto
                {
                    FieldName = fieldName,
                    Message = message
                }
            ]
        };
    }
}
