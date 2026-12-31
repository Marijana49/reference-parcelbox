namespace ParcelBox.Application.DTOs.PickupDelegations;

public sealed class ValidateDelegationQrDTO
{
    public Guid ParcelId { get; set; }

    public string QrCode { get; set; } = string.Empty;

    public ValidateDelegationQrDTO()
    {
    }

    public ValidateDelegationQrDTO(Guid parcelId, string qrCode)
    {
        ParcelId = parcelId;
        QrCode = qrCode;
    }
}
