namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class PaymentsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? PaymentTypeId { get; set; }
    public string? PaymentProviderId { get; set; }
    public string? StatusId { get; set; }
    public decimal? Subtotal { get; set; }
    public decimal? Tax { get; set; }
    public decimal? Total { get; set; }
    public decimal? AmountMoney { get; set; }
    public DateTime CreatedAt { get; set; }
}
