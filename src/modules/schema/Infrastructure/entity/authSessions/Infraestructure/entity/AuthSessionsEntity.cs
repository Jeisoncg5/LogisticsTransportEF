namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class AuthSessionsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? DeviceInfo { get; set; }
    public DateTime CreatedAt { get; set; }
}
