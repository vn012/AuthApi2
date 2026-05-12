namespace Domain.Entities;

public class TbUserSoftwareAccess
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SoftwareId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public TbUser User { get; set; } = null!;
    public TbSoftware Software { get; set; } = null!;
}
