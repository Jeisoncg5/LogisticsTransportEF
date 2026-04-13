namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class VehiclesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Plate { get; set; }
    public string? TypeVehicleId { get; set; }
    public string? Model { get; set; }
    public string? Brand { get; set; }
    public string? Color { get; set; }
    public string? Year { get; set; }
    public string? OwnerId { get; set; }
    public string? ChassisNumber { get; set; }
    public bool IsActive { get; set; }
}
