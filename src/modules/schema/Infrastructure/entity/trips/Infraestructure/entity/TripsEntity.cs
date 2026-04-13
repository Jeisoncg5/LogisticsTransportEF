namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TripsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? DriverId { get; set; }
    public string? ManifestNumber { get; set; }
    public string? TrackingIssue { get; set; }
    public string? StatusId { get; set; }
    public bool IsActive { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime CreatedAt { get; set; }
}
