namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class DriversVehiclesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? DriverId { get; set; }
    public string? VehicleId { get; set; }
    public DateTime AssignedAt { get; set; }
    public bool IsCurrent { get; set; }
}
