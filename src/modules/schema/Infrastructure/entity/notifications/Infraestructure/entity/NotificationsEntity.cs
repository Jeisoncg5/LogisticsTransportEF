namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class NotificationsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? Title { get; set; }
    public string? NotificationTypeId { get; set; }
    public string? Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
