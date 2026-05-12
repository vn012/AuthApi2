namespace Application.DTOs.Users.Responses;

public class PagedUserResponse
{
    public IReadOnlyCollection<UserResponseDTO> Items { get; set; } = Array.Empty<UserResponseDTO>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
