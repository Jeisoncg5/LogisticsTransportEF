namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class LoadsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? CustomerId { get; set; }
    public string? OriginCityId { get; set; }
    public string? DestinationCityId { get; set; }
    public decimal? OriginCoordsLat { get; set; }
    public decimal? OriginCoordsLng { get; set; }
    public decimal? DestinationCoordsLat { get; set; }
    public decimal? DestinationCoordsLng { get; set; }
    public string? GrowingAddress { get; set; }
    public decimal? VolumeM3 { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? WheatPrice { get; set; }
    public string? TypeLoadId { get; set; }
    public string? StatusId { get; set; }
    public DateTime CreatedAt { get; set; }
}
