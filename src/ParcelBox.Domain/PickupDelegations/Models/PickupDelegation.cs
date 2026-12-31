using ParcelBox.Domain.PickupDelegations.Enums;

namespace ParcelBox.Domain.PickupDelegations.Models;

public sealed class PickupDelegation
{
    public Guid Id { get; set; }
    public Guid ParcelId { get; set; }
    public string DelegatePhone { get; set; } = string.Empty;
    public string QrCodeHash { get; set; } = string.Empty;
    public PickupDelegationStatus Status { get; set; }
    public int FailedAttempts { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
}
