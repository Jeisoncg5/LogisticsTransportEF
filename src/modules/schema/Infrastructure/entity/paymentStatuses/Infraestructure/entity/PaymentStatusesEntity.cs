namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PaymentStatusesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public decimal? BaseCreditPrice { get; set; }
}
