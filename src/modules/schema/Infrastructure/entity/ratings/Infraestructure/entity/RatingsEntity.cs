namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class RatingsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? EvaluatorId { get; set; }
    public string? EvaluatedId { get; set; }
    public short? Score { get; set; }
    public string? Comment { get; set; }
}
