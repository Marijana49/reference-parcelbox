namespace ParcelBox.Application.DTOs.PickupDelegations;

public sealed class ValidateDelegationQrDto
{
    public Guid ParcelId { get; set; }

    public string QrCode { get; set; } = string.Empty;

    public ValidateDelegationQrDto()
    {
    }

    public ValidateDelegationQrDto(Guid parcelId, string qrCode)
    {
        ParcelId = parcelId;
        QrCode = qrCode;
    }
}
