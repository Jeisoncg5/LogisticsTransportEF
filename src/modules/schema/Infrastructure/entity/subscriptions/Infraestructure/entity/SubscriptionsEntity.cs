namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class SubscriptionsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? SubscriptionTypeId { get; set; }
    public string? CompanyId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool AutoRenew { get; set; }
}
