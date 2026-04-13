namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class AuditLogEntity
{
    public string Id { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? Title { get; set; }
    public string? RecordId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; }
}
