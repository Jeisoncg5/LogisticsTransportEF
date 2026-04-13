namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CountriesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? IsoCode { get; set; }
    public string? Name { get; set; }
    public string? PhoneCode { get; set; }
}
