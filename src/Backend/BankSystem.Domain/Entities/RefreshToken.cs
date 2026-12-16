using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public string? DeviceId { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public string? ReplacedByTokenHash { get; private set; }
    public string? CreatedByIp { get; private set; }
    public string? RevokedByIp { get; private set; }

    public User? User { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, DateTime expiresAtUtc, string? deviceId = null, string? createdByIp = null)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
        DeviceId = deviceId;
        CreatedByIp = createdByIp;
    }

    public void Revoke(DateTime utcNow, string? ipAddress = null, string? replacedByTokenHash = null)
    {
        RevokedAtUtc = utcNow;
        RevokedByIp = ipAddress;
        ReplacedByTokenHash = replacedByTokenHash;
        MarkUpdated(utcNow);
    }
}
