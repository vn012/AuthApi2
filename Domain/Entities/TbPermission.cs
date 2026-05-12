using System.Collections.Generic;

namespace Domain.Entities;

public class TbPermission
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int SoftwareId { get; set; }
    public bool IsActive { get; set; }

    public TbSoftware Software { get; set; } = null!;
    public ICollection<TbRolePermission> RolePermissions { get; set; } = new List<TbRolePermission>();
    public ICollection<TbUserPermission> UserPermissions { get; set; } = new List<TbUserPermission>();
}
