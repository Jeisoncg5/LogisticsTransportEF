namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PersonsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? CityId { get; set; }
    public bool IsAvailable { get; set; }
    public string? PersonStatusId { get; set; }
}
