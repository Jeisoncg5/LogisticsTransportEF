namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class LoadStatusHistoryEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
