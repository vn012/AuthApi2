namespace Domain.Entities;

public class TbRefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string DeviceInfo { get; set; }
    public required string IpAddress { get; set; }

    public TbUser User { get; set; } = null!;
}
