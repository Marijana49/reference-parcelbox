namespace ParcelBox.Application.DTOs.Notifications;

public sealed class DelegationRevokedNotificationDto
{
    public string RecipientPhone { get; set; } = string.Empty;
    public string TrackingCode { get; set; } = string.Empty;

    public DelegationRevokedNotificationDto()
    {
    }

    public DelegationRevokedNotificationDto(string delegatePhone, string trackingCode)
    {
        RecipientPhone = delegatePhone;
        TrackingCode = trackingCode;
    }
}