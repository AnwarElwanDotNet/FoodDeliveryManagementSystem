namespace WebApi.Models;

public class ApiError
{
    public string Message { get; set; } = string.Empty;
    public string? Code { get; set; }   // NOT_FOUND, REQUIRED, VALIDATION_ERROR
    public string? Field { get; set; }  // Name, Email...
}