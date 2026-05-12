using System.Collections.Generic;

namespace Domain.Entities;

public class TbSoftware
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<TbPermission> Permissions { get; set; } = new List<TbPermission>();
    public ICollection<TbUserSoftwareAccess> UserSoftwareAccesses { get; set; } = new List<TbUserSoftwareAccess>();
    public ICollection<TbUserRole> UserRoles { get; set; } = new List<TbUserRole>();
}
