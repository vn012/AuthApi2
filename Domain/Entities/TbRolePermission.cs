namespace Domain.Entities;

public class TbRolePermission
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }

    public TbRole Role { get; set; } = null!;
    public TbPermission Permission { get; set; } = null!;
}
