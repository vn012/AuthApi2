using System.Collections.Generic;

namespace Domain.Entities;

public class TbUser
{
    public int Id { get; set; }
    public int ColaboradorId { get; set; }
    public string? Email { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public string? PasswordSalt { get; set; }
    public bool IsActive { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<TbUserSoftwareAccess> UserSoftwareAccesses { get; set; } = new List<TbUserSoftwareAccess>();
    public ICollection<TbUserRole> UserRoles { get; set; } = new List<TbUserRole>();
    public ICollection<TbUserPermission> UserPermissions { get; set; } = new List<TbUserPermission>();
    public ICollection<TbRefreshToken> RefreshTokens { get; set; } = new List<TbRefreshToken>();
    public ICollection<TbAuthLog> AuthLogs { get; set; } = new List<TbAuthLog>();
}
