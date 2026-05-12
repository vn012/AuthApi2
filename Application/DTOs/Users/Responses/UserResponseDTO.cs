namespace Application.DTOs.Users.Responses;

public class UserResponseDTO
{
    public int Id { get; set; }
    public int ColaboradorId { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
