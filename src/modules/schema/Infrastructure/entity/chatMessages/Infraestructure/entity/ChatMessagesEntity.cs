namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class ChatMessagesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? ChatRoomId { get; set; }
    public string? SenderId { get; set; }
    public string? MessageTypeId { get; set; }
    public string? MessageContent { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
