namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class DocumentRequiredVehicleEntity
{
    public string Id { get; set; } = string.Empty;
    public string? TypeVehicleId { get; set; }
    public string? TypeDocumentId { get; set; }
    public bool IsRequired { get; set; }
}
