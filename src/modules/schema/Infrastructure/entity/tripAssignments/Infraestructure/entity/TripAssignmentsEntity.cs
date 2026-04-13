namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TripAssignmentsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? DriverId { get; set; }
    public string? AssignmentRoleId { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}
