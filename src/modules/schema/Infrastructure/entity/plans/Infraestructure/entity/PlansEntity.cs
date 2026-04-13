namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PlansEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public decimal? CreditAmount { get; set; }
    public decimal? Price { get; set; }
    public bool IsCurrent { get; set; }
}
