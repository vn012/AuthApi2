namespace Application.DTOs.Common;

public class ErrorResponse
{
    public bool Success { get; init; } = false;
    public string Message { get; init; } = string.Empty;
    public object? Errors { get; init; }

    public static ErrorResponse Create(string message, object? errors = null) => new() { Message = message, Errors = errors };
}
