namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CityPricingRulesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? CityId { get; set; }
    public decimal? BaseCreditPrice { get; set; }
    public bool IsActive { get; set; }
}
