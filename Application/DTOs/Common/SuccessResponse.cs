namespace Application.DTOs.Common;

public class SuccessResponse<T>
{
    public bool Success { get; init; } = true;
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static SuccessResponse<T> Create(T? data, string message) => new() { Data = data, Message = message };
}
