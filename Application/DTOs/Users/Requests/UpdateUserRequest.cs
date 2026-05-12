namespace Application.DTOs.Users.Requests;

public class UpdateUserRequest
{
    public int ColaboradorId { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
}
