namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PersonTransportEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? CompanyId { get; set; }
    public string? RelationTypeId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
