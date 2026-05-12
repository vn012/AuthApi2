namespace Domain.Entities;

public class TbUserPermission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PermissionId { get; set; }
    public bool Granted { get; set; }
    public int? SoftwareId { get; set; }

    public TbUser User { get; set; } = null!;
    public TbPermission Permission { get; set; } = null!;
    public TbSoftware? Software { get; set; }
}
