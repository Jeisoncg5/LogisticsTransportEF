namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CreditWalletEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? CompanyId { get; set; }
    public decimal? Balance { get; set; }
    public DateTime LastUpdate { get; set; }
}
