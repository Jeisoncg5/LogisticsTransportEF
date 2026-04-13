namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class VehiclesStatusLogEntity
{
    public string Id { get; set; } = string.Empty;
    public string? VehicleId { get; set; }
    public string? StatusId { get; set; }
    public DateTime ChangedAt { get; set; }
    public string? ChangedBy { get; set; }
}
