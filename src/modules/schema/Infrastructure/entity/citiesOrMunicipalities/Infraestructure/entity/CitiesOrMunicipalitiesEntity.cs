namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CitiesOrMunicipalitiesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? StateRegId { get; set; }
    public string? Name { get; set; }
    public decimal? CoordinatesLat { get; set; }
    public decimal? CoordinatesLng { get; set; }
}
