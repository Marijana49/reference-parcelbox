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

    public async Task<Result<DelegationCreatedDTO, PickupDelegationError>> CreateDelegationAsync(CreateDelegationRequestDto dto, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.Add(DelegationValidityPeriod);

        if (dto.ParcelId == Guid.Empty)
        {
            return Result<DelegationCreatedDTO, PickupDelegationError>.Failure(PickupDelegationError.ParcelNotFound);
        }

        if (string.IsNullOrWhiteSpace(dto.DelegatePhone))
        {
            return Result<DelegationCreatedDTO, PickupDelegationError>.Failure(PickupDelegationError.InvalidPhoneNumber);
        }
        
        var existingDelegation = await _pickupDelegationRepository.GetByParcelIdAsync(dto.ParcelId, cancellationToken);
        if (existingDelegation is not null && existingDelegation.Status == PickupDelegationStatus.Active && existingDelegation.ExpiresAt > now)
        {
            return Result<DelegationCreatedDTO, PickupDelegationError>.Failure(PickupDelegationError.DelegationAlreadyExists);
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
            return Result<DelegationCreatedDTO, PickupDelegationError>.Failure(PickupDelegationError.PersistenceUnavailable);
        }

        var notificationDto = new DelegationCreatedNotificationDto
        {
            DelegatePhone = normalizedPhone,
            TrackingCode = dto.ParcelId.ToString(),
            QrCode = plainQrCode,
            ExpiresAt = expiresAt
        };

        await _notificationService.SendDelegationNotificationAsync(notificationDto, cancellationToken);

        var resultDto = new DelegationCreatedDTO
        {
            DelegationId = delegation.Id,
            QrCode = plainQrCode,
            ExpiresAt = expiresAt,
            Status = delegation.Status
        };
        
        return Result<DelegationCreatedDTO, PickupDelegationError>.Success(resultDto);
    }

    public async Task<Result<DelegationCreatedDTO, PickupDelegationError>> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<PickupDelegationError>> RevokeDelegationAsync(Guid delegationId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<ValidateDelegationQrDTO, PickupDelegationError>> ValidateAndUseQrCodeAsync(ValidateDelegationQrDTO dto, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}