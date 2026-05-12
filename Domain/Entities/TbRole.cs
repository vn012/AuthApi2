using System.Collections.Generic;

namespace Domain.Entities;

public class TbRole
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<TbUserRole> UserRoles { get; set; } = new List<TbUserRole>();
    public ICollection<TbRolePermission> RolePermissions { get; set; } = new List<TbRolePermission>();
}
