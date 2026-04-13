namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public class AuthCredentialsEntity
{
    public string Id { get; set; } = string.Empty;
    public string? PersonId { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LockUntil { get; set; }
    public bool IsActive { get; set; }
}
