namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class LoadDriversEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? DriverId { get; set; }
    public DateTime? AssignDate { get; set; }
    public DateTime? UnassignDate { get; set; }
    public string? ReassignmentReason { get; set; }
}
