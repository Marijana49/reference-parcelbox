using ParcelBox.Domain.PickupDelegations.Enums;

namespace ParcelBox.Application.Service.DTOs.PickupDelegations;

public sealed class DelegationDetailsDTO
{
    public Guid DelegationId { get; set; }
    public Guid ParcelId { get; set; }
    public PickupDelegationStatus Status { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public int FailedAttempts { get; set; }
    

    public DelegationDetailsDTO()
    {
    }

    public DelegationDetailsDTO(Guid delegationId, Guid parcelId, PickupDelegationStatus status, DateTimeOffset expiresAt, int failedAttempts)
    {
        DelegationId = delegationId;
        ParcelId = parcelId;
        Status = status;
        ExpiresAt = expiresAt;
        FailedAttempts = failedAttempts;
    }
}
