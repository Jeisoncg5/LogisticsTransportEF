namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class ConductorDocumentsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? DriverId { get; set; }
    public string? DocumentType { get; set; }
    public string? FileUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
