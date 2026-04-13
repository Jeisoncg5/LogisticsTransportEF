namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PriceHistoryEntity
{
    public string Id { get; set; } = string.Empty;
    public string? OriginCityId { get; set; }
    public string? DestinationCityId { get; set; }
    public string? TypeLoadId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? AveragePrice { get; set; }
    public decimal? ReferencePrice { get; set; }
    public DateTime? ReferenceDate { get; set; }
}
