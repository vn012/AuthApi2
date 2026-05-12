namespace Application.DTOs.Users.Requests;

public class CreateUserRequest
{
    public int ColaboradorId { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PasswordSalt { get; set; }
}
