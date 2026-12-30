namespace ParcelBox.Application.DTOs.Notifications;

public sealed class DelegationCreatedNotificationDto
{
    public string DelegatePhone { get; set; } = string.Empty;
    public string TrackingCode { get; set; } = string.Empty;
    public string QrCode { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }

    public DelegationCreatedNotificationDto()
    {
    }

    public DelegationCreatedNotificationDto(string delegatePhone, string trackingCode, string qrCode, DateTimeOffset expiresAt)
    {
        DelegatePhone = delegatePhone;
        TrackingCode = trackingCode;
        QrCode = qrCode;
        ExpiresAt = expiresAt;
    }
}