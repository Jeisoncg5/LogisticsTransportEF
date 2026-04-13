namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class LoadSuggestionsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? CurrentLoadId { get; set; }
    public string? Suggestion { get; set; }
    public decimal? Score { get; set; }
}
