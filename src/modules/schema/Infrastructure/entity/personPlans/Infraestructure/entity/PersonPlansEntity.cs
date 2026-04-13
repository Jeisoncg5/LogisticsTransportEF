namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PersonPlansEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? PlanId { get; set; }
    public string? PaymentId { get; set; }
    public decimal? Balance { get; set; }
    public decimal? UnitPriceAtPurchase { get; set; }
}
