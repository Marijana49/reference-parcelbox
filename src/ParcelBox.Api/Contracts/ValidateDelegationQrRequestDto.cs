namespace ParcelBox.Api.Contracts;

public sealed class ValidateDelegationQrRequestDto
{
    public Guid ParcelId { get; set; }
    public string QrCode { get; set; } = string.Empty;

    public ValidateDelegationQrRequestDto()
    {
    }

    public ValidateDelegationQrRequestDto(Guid parcelId, string qrCode)
    {
        ParcelId = parcelId;
        QrCode = qrCode;
    }
}