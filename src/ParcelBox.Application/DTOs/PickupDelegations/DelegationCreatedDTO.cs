using ParcelBox.Domain.PickupDelegations.Enums;

namespace ParcelBox.Application.DTOs.PickupDelegations;

public sealed class DelegationCreatedDTO
{
    public Guid DelegationId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public PickupDelegationStatus Status { get; set; }

    public DelegationCreatedDTO()
    {
    }

    public DelegationCreatedDTO(Guid delegationId, string qrCode, DateTimeOffset expiresAt, PickupDelegationStatus status)
    {
        DelegationId = delegationId;
        QrCode = qrCode;
        ExpiresAt = expiresAt;
        Status = status;
    }
}
