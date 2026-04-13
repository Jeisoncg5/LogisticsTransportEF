namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TypeVehiclesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public decimal? CapacityKg { get; set; }
    public short? Scales { get; set; }
    public decimal? OrderNum { get; set; }
}
