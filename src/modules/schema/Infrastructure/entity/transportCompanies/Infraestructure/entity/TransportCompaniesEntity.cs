namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class TransportCompaniesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? Nit { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public string? CityId { get; set; }
    public string? Origin { get; set; }
    public string? LegalRepresentative { get; set; }
    public string? StatusId { get; set; }
}
