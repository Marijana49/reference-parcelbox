using System.Text.RegularExpressions;
using ParcelBox.Application.Common.Results;
using ParcelBox.Application.DTOs.Notifications;
using ParcelBox.Application.DTOs.PickupDelegations;
using ParcelBox.Application.Enums;
using ParcelBox.Application.Interfaces.Persistence;
using ParcelBox.Application.Interfaces.Security;
using ParcelBox.Application.Interfaces.Services;
using ParcelBox.Application.Service;
using ParcelBox.Domain.PickupDelegations.Enums;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Services;

public class PickupDelegationService : IPickupDelegationService
{
    private const int MaxFailedAttempts = 3;
    private static readonly TimeSpan DelegationValidityPeriod = TimeSpan.FromHours(24);

    private readonly IPickupDelegationRepository _pickupDelegationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPickupCodeService _pickupCodeService;
    private readonly INotificationService _notificationService;

    public PickupDelegationService(
        IPickupDelegationRepository pickupDelegationRepository,
        IUnitOfWork unitOfWork,
        IPickupCodeService pickupCodeService,
        INotificationService notificationService)
    {
        _pickupDelegationRepository = pickupDelegationRepository;
        _unitOfWork = unitOfWork;
        _pickupCodeService = pickupCodeService;
        _notificationService = notificationService;
    }

    public async Task<Result<DelegationCreatedDto, PickupDelegationError>> CreateDelegationAsync(CreateDelegationRequestDto dto, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.Add(DelegationValidityPeriod);

        if (dto.ParcelId == Guid.Empty)
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.ParcelNotFound);
        }

        if (string.IsNullOrWhiteSpace(dto.DelegatePhone) || !Regex.IsMatch(dto.DelegatePhone.Trim(), @"^\+?[0-9]{8,15}$"))
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.InvalidPhoneNumber);
        }
        
        var existingDelegation = await _pickupDelegationRepository.GetByParcelIdAsync(dto.ParcelId, cancellationToken);
        if (existingDelegation is not null && existingDelegation.Status == PickupDelegationStatus.Active && existingDelegation.ExpiresAt > now)
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationAlreadyExists);
        }
       
       var normalizedPhone = dto.DelegatePhone.Trim();
       var plainQrCode = _pickupCodeService.Generate();
       var qrCodeHash = _pickupCodeService.Hash(plainQrCode);

        var delegation = new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = dto.ParcelId,
            DelegatePhone = normalizedPhone,
            QrCodeHash = qrCodeHash,
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 0,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };

        await _pickupDelegationRepository.AddAsync(delegation, cancellationToken);
        var saved = await _unitOfWork.TrySaveChangesAsync(cancellationToken);

        if (!saved)
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.PersistenceUnavailable);
        }

        var notificationDto = new DelegationCreatedNotificationDto
        {
            DelegatePhone = normalizedPhone,
            TrackingCode = dto.ParcelId.ToString(),
            QrCode = plainQrCode,
            ExpiresAt = expiresAt
        };

        await _notificationService.SendDelegationNotificationAsync(notificationDto, cancellationToken);

        var resultDto = new DelegationCreatedDto
        {
            DelegationId = delegation.Id,
            QrCode = plainQrCode,
            ExpiresAt = expiresAt,
            Status = delegation.Status
        };
        
        return Result<DelegationCreatedDto, PickupDelegationError>.Success(resultDto);
    }

    public async Task<Result<DelegationCreatedDto, PickupDelegationError>> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        if (parcelId == Guid.Empty)
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.ParcelNotFound);
        }

        var delegation = await _pickupDelegationRepository.GetByParcelIdAsync(parcelId, cancellationToken);

        if (delegation is null)
        {
            return Result<DelegationCreatedDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationNotFound);
        }

        var resultDto = new DelegationCreatedDto
        {
            DelegationId = delegation.Id,
            QrCode = _pickupCodeService.Generate(),
            ExpiresAt = delegation.ExpiresAt,
            Status = delegation.Status
        };

        return Result<DelegationCreatedDto, PickupDelegationError>.Success(resultDto);
    }

    public async Task<Result<PickupDelegationError>> RevokeDelegationAsync(Guid delegationId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var delegation = await _pickupDelegationRepository.GetByIdAsync(delegationId, cancellationToken);

        if (delegation is null)
        {
            return Result<PickupDelegationError>.Failure(PickupDelegationError.DelegationNotFound);
        }

        if (delegation.Status == PickupDelegationStatus.Used)
        {
            return Result<PickupDelegationError>.Failure(PickupDelegationError.DelegationAlreadyUsed);
        }

        delegation.Status = PickupDelegationStatus.Revoked;
        delegation.RevokedAt = now;

        await _pickupDelegationRepository.UpdateAsync(delegation, cancellationToken);

        var saved = await _unitOfWork.TrySaveChangesAsync(cancellationToken);

        if (!saved)
        {
            return Result<PickupDelegationError>.Failure(PickupDelegationError.PersistenceUnavailable);
        }

        var notificationDto = new DelegationRevokedNotificationDto
        {
            RecipientPhone = delegation.DelegatePhone,
            TrackingCode = delegation.ParcelId.ToString(),
        };

        await _notificationService.SendDelegationRevokedNotificationAsync(notificationDto, cancellationToken);

        return Result<PickupDelegationError>.Success();
    }

    public async Task<Result<ValidateDelegationQrDto, PickupDelegationError>> ValidateAndUseQrCodeAsync(ValidateDelegationQrDto dto, CancellationToken cancellationToken)
    {
        if (dto.ParcelId == Guid.Empty)
        {
            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.ParcelNotFound);
        }

        if (string.IsNullOrWhiteSpace(dto.QrCode))
        {
            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.InvalidQrCode);
        }

        var delegation = await _pickupDelegationRepository.GetByParcelIdAsync(dto.ParcelId, cancellationToken);

        if (delegation is null)
        {
            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationNotFound);
        }

        switch (delegation.Status)
        {
            case PickupDelegationStatus.Revoked:
                return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationRevoked);
            case PickupDelegationStatus.Used:
                return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationAlreadyUsed);
            case PickupDelegationStatus.Locked:
                return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationLocked);
        }

        if (delegation.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            delegation.Status = PickupDelegationStatus.Expired;
            await _pickupDelegationRepository.UpdateAsync(delegation, cancellationToken);
            await _unitOfWork.TrySaveChangesAsync(cancellationToken);

            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.DelegationExpired);
        }

        var isValid = _pickupCodeService.Verify(dto.QrCode, delegation.QrCodeHash);
        if (!isValid)
        {
            delegation.FailedAttempts++;
            if (delegation.FailedAttempts >= MaxFailedAttempts)
            {
                delegation.Status = PickupDelegationStatus.Locked;
            }
            await _pickupDelegationRepository.UpdateAsync(delegation, cancellationToken);

            var saved = await _unitOfWork.TrySaveChangesAsync(cancellationToken);
            if (!saved)
            {
                return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.PersistenceUnavailable);
            }

            var error = delegation.Status == PickupDelegationStatus.Locked
                ? PickupDelegationError.DelegationLocked
                : PickupDelegationError.InvalidQrCode;
                
            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(error);
        }

        delegation.Status = PickupDelegationStatus.Used;
        delegation.UsedAt = DateTimeOffset.UtcNow;

        await _pickupDelegationRepository.UpdateAsync(delegation, cancellationToken);

        var savedSuccessfully = await _unitOfWork.TrySaveChangesAsync(cancellationToken);
        if (!savedSuccessfully)
        {
            return Result<ValidateDelegationQrDto, PickupDelegationError>.Failure(PickupDelegationError.PersistenceUnavailable);
        }

        return Result<ValidateDelegationQrDto, PickupDelegationError>.Success(dto);
    }
}
