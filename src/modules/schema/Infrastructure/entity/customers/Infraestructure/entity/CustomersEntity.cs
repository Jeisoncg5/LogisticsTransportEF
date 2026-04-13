namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class CustomersEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public bool IsFrequent { get; set; }
}
