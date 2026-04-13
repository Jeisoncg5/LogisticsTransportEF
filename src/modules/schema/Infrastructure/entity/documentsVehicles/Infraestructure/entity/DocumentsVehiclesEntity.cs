namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class DocumentsVehiclesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? VehicleId { get; set; }
    public string? DocumentNumber { get; set; }
    public string? TypeDocumentId { get; set; }
    public string? DocumentStatusId { get; set; }
    public DateTime CreatedAt { get; set; }
}
