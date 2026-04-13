namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TripStatusHistoryEntity
{
    public string Id { get; set; } = string.Empty;
    public string? TripId { get; set; }
    public string? Name { get; set; }
    public decimal? LocationLat { get; set; }
    public decimal? LocationLng { get; set; }
    public DateTime CreatedAt { get; set; }
}
