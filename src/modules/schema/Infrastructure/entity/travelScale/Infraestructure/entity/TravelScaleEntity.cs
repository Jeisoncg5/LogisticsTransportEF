namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TravelScaleEntity
{
    public string Id { get; set; } = string.Empty;
    public string? TripId { get; set; }
    public string? Name { get; set; }
    public short? OrderNum { get; set; }
    public DateTime? ArrivalEstimated { get; set; }
    public DateTime? ArrivalActual { get; set; }
}
