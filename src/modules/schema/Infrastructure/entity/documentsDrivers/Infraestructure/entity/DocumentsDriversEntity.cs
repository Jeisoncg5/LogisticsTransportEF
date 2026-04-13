namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class DocumentsDriversEntity
{
    public string Id { get; set; } = string.Empty;
    public string? TypeDocumentId { get; set; }
    public string? DriverId { get; set; }
    public string? DocumentNumber { get; set; }
    public string? FileUrl { get; set; }
    public string? DocumentStatusId { get; set; }
}
