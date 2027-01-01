using ParcelBox.Application.DTOs.Notifications;
using ParcelBox.Application.Enums;
using ParcelBox.Application.Interfaces.Services;

namespace ParcelBox.Application.Tests.Services;

public sealed class NotificationServiceSpy : INotificationService
    {
        public int CreatedCount { get; private set; } 
        public int RevokedCount { get; private set; }

        public Task<PickupMessageStatus> SendDelegationNotificationAsync(DelegationCreatedNotificationDto notification, CancellationToken cancellationToken)
        {
           CreatedCount++;
           return Task.FromResult(default(PickupMessageStatus));
        }

        public Task<PickupMessageStatus> SendDelegationRevokedNotificationAsync(DelegationRevokedNotificationDto notification, CancellationToken cancellationToken)
        {
            RevokedCount++;
            return Task.FromResult(default(PickupMessageStatus));
        }

        public Task<PickupMessageStatus> SendPickupCodeAsync(PickupNotificationDto notification, CancellationToken cancellationToken)
        {
            return Task.FromResult(default(PickupMessageStatus));
        }

        public Task<PickupMessageStatus> SendPickupReminderAsync(ParcelNoticeDto notice, CancellationToken cancellationToken)
        {
            return Task.FromResult(default(PickupMessageStatus));
        }

        public Task<PickupMessageStatus> SendReturnNoticeAsync(ParcelNoticeDto notice, CancellationToken cancellationToken)
        {
            return Task.FromResult(default(PickupMessageStatus));
        }
    }