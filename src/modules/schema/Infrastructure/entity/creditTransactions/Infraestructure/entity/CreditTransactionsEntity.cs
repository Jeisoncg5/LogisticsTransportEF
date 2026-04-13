namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CreditTransactionsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? WalletId { get; set; }
    public string? TransactionTypeId { get; set; }
    public decimal? Amount { get; set; }
    public decimal? BalanceAfter { get; set; }
    public string? ReferenceId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
