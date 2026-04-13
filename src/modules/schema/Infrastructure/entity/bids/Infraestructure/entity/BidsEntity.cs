namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class BidsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? VehicleId { get; set; }
    public decimal? Amount { get; set; }
    public int? EtaToPickupMin { get; set; }
    public DateTime StatusDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
