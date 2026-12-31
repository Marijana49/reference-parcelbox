namespace ParcelBox.Application.DTOs.PickupDelegations;

public sealed class CreateDelegationRequestDto
{
    public Guid ParcelId { get; set; }

    public string DelegatePhone { get; set; } = string.Empty;

    public CreateDelegationRequestDto()
    {
    }

    public CreateDelegationRequestDto(Guid parcelId, string delegatePhone)
    {
        ParcelId = parcelId;
        DelegatePhone = delegatePhone;
    }
}
