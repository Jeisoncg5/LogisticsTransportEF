namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class DisputesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? ReasonDisputeId { get; set; }
    public string? DisputeStatusId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
