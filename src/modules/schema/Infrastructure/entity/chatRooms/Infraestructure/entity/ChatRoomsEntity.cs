namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class ChatRoomsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? LastUid { get; set; }
    public string? StatusId { get; set; }
    public DateTime CreatedAt { get; set; }
}
