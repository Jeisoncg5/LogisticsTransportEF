namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class LoadImagesEntity
{
    public string Id { get; set; } = string.Empty;
    public string? LoadId { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
}
