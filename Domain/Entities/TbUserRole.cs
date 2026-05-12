namespace Domain.Entities;

public class TbUserRole
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? SoftwareId { get; set; }

    public TbUser User { get; set; } = null!;
    public TbRole Role { get; set; } = null!;
    public TbSoftware? Software { get; set; }
}
