namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class ChatParticipantsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? ChatRoomId { get; set; }
    public string? PersonId { get; set; }
}
