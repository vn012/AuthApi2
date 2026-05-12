using Domain.Enums;

namespace Domain.Entities;

public class TbAuthLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public AuthActionType Action { get; set; }
    public required string IpAddress { get; set; }
    public required string UserAgent { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Metadata { get; set; } // JSON

    public TbUser? User { get; set; }
}
