namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CompanyVehiclesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? CompanyId { get; set; }
    public string? VehicleId { get; set; }
    public bool IsActive { get; set; }
}
