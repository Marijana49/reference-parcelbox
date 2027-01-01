using ParcelBox.Application.DTOs.PickupDelegations;
using ParcelBox.Application.Enums;
using ParcelBox.Application.Services;
using ParcelBox.Application.Tests.TestDoubles;
using ParcelBox.Domain.PickupDelegations.Enums;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Tests.Services;

public sealed class PickupDelegationServiceTests
{
    private readonly PickupDelegationRepositoryFake _repository = new();
    private readonly UnitOfWorkFake _unitOfWork = new();
    private readonly PickupCodeServiceFake _pickupCodeService = new();
    private readonly NotificationServiceSpy _notifications = new();
    private readonly PickupDelegationService _service;

    public PickupDelegationServiceTests()
    {
        _service = new PickupDelegationService(
            _repository,
            _unitOfWork,
            _pickupCodeService,
            _notifications);
    }

    [Fact]
    public async Task CreateDelegationAsync_Fails_WhenPhoneNumberIsInvalid()
    {
        var parcelId = Guid.NewGuid();
        
        var result = await _service.CreateDelegationAsync(
            new CreateDelegationRequestDto { 
                ParcelId = parcelId, 
                DelegatePhone = "invalid-phone" }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.InvalidPhoneNumber, result.Error);
        Assert.Empty(_repository.PickupDelegations);
        Assert.Equal(0, _unitOfWork.SaveCalls);
    }

    [Fact]
    public async Task CreateDelegationAsync_Fails_WhenParcelNotFound()
    {        
        var result = await _service.CreateDelegationAsync(
            new CreateDelegationRequestDto { 
                ParcelId = Guid.Empty, 
                DelegatePhone = "+38166548752" }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.ParcelNotFound, result.Error);
        Assert.Empty(_repository.PickupDelegations);
        Assert.Equal(0, _unitOfWork.SaveCalls);
        Assert.Equal(0, _notifications.CreatedCount);
    }

    [Fact]
    public async Task CreateDelegationAsync_CreateActiveDelegation_AndSendNotification()
    {
        var parcelId = Guid.NewGuid();
        
        var result = await _service.CreateDelegationAsync(
            new CreateDelegationRequestDto { 
                ParcelId = parcelId, 
                DelegatePhone = "+38166548752" }, CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.NotNull(result.Value);
        Assert.Equal(PickupDelegationStatus.Active, result.Value!.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Value.QrCode));

        var delegation = Assert.Single(_repository.PickupDelegations);
        Assert.Equal(parcelId, delegation.ParcelId);
        Assert.Equal("+38166548752", delegation.DelegatePhone);
        Assert.Equal(PickupDelegationStatus.Active, delegation.Status);
        Assert.Equal(0, delegation.FailedAttempts);
        Assert.Equal(TimeSpan.FromHours(24), delegation.ExpiresAt - delegation.CreatedAt);
        Assert.Equal(1, _unitOfWork.SaveCalls);
        Assert.Equal(1, _notifications.CreatedCount);
    }

    [Fact]
    public async Task CreateDelegationAsync_Fails_WhenDelegationAlreadyExists()
    {
        var parcelId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        await _repository.AddAsync(new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 0,
            CreatedAt = now.AddHours(-1),
            ExpiresAt = now.AddHours(20)
        }, CancellationToken.None);

        var result = await _service.CreateDelegationAsync(
            new CreateDelegationRequestDto
            {
                ParcelId = parcelId,
                DelegatePhone = "+38166548752"
            }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationAlreadyExists, result.Error);
        Assert.Single(_repository.PickupDelegations);
        Assert.Equal(0, _unitOfWork.SaveCalls);
    }

    [Fact]
    public async Task GetByParcelIdAsync_Fails_WhenParcelNotFound()
    {
        var result = await _service.GetByParcelIdAsync(Guid.Empty, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.ParcelNotFound, result.Error);
    }

    [Fact]
    public async Task GetByParcelIdAsync_Fails_WhenNotFound()
    {
        var result = await _service.GetByParcelIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationNotFound, result.Error);
    }

    [Fact]
    public async Task GetByParcelIdAsync_ReturnsDelegation_WhenFound()
    {
        var parcelId = Guid.NewGuid();
        var existing = new PickupDelegation{
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 0,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        };

        await _repository.AddAsync(existing, CancellationToken.None);

        var result = await _service.GetByParcelIdAsync(parcelId, CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.NotNull(result.Value);
        Assert.Equal(existing.Id, result.Value!.DelegationId);
        Assert.Equal(existing.Status, result.Value.Status);
        Assert.Equal(existing.ExpiresAt, result.Value.ExpiresAt);
    }

    [Fact]
    public async Task RevokeDelegationAsync_RevokeActiveDelegation_SendNotification()
    {
        var now = DateTimeOffset.UtcNow;
        var existing = new PickupDelegation{
            Id = Guid.NewGuid(),
            ParcelId = Guid.NewGuid(),
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 0,
            CreatedAt = now.AddHours(-1),
            ExpiresAt = now.AddHours(20)
        };

        await _repository.AddAsync(existing, CancellationToken.None);

        var result = await _service.RevokeDelegationAsync(existing.Id, now, CancellationToken.None);

        Assert.False(result.IsFailure);
        var updatedDelegation = await _repository.GetByIdAsync(existing.Id, CancellationToken.None);
        Assert.NotNull(updatedDelegation);
        Assert.Equal(PickupDelegationStatus.Revoked, updatedDelegation!.Status);
        Assert.Equal(now, updatedDelegation.RevokedAt);
        Assert.Equal(1, _unitOfWork.SaveCalls);
        Assert.Equal(1, _notifications.RevokedCount);
    }

    [Fact]
    public async Task RevokeDelegationAsync_Fails_WhenDelegationNotFound()
    {
        var result = await _service.RevokeDelegationAsync(Guid.NewGuid(), DateTimeOffset.UtcNow, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationNotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCalls);
    }

    [Fact]
    public async Task ValidateAndUseQrCodeAsync_Fails_WhenRevoked()
    {
        var parcelId = Guid.NewGuid();
        await _repository.AddAsync(new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Revoked,
            FailedAttempts = 0,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        }, CancellationToken.None);

        var result = await _service.ValidateAndUseQrCodeAsync(
            new ValidateDelegationQrDto
            {
                ParcelId = parcelId,
                QrCode = "hash-value"
            }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationRevoked, result.Error);
    }

    [Fact]
    public async Task ValidateAndUseQrCodeAsync_Fails_WhenUsed()
    {
        var parcelId = Guid.NewGuid();
        await _repository.AddAsync(new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Used,
            FailedAttempts = 0,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        }, CancellationToken.None);

        var result = await _service.ValidateAndUseQrCodeAsync(
            new ValidateDelegationQrDto
            {
                ParcelId = parcelId,
                QrCode = "hash-value"
            }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationAlreadyUsed, result.Error);
    }

    [Fact]
    public async Task ValidateAndUseQrCodeAsync_Fails_WhenLocked()
    {
        var parcelId = Guid.NewGuid();
        await _repository.AddAsync(new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = "hash-value",
            Status = PickupDelegationStatus.Locked,
            FailedAttempts = 3,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        }, CancellationToken.None);

        var result = await _service.ValidateAndUseQrCodeAsync(
            new ValidateDelegationQrDto
            {
                ParcelId = parcelId,
                QrCode = "hash-value"
            }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationLocked, result.Error);
    }

    [Fact]
    public async Task ValidateAndUseQrCode_LockDelegationAfterThreeFailedAttempts()
    {
        var parcelId = Guid.NewGuid();
        var code = _pickupCodeService.Code;
        var delegation = new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = _pickupCodeService.Hash(code),
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 2,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        };

        await _repository.AddAsync(delegation, CancellationToken.None);

        var result = await _service.ValidateAndUseQrCodeAsync(
            new ValidateDelegationQrDto
            {
                ParcelId = parcelId,
                QrCode = "wrong-hash"
            }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PickupDelegationError.DelegationLocked, result.Error);

        var updated = await _repository.GetByParcelIdAsync(parcelId, CancellationToken.None);
        Assert.Equal(3, updated!.FailedAttempts);
        Assert.Equal(PickupDelegationStatus.Locked, updated.Status);
    }

    [Fact]
    public async Task ValidateAndUseQrCodeAsync_WhenQrCodeIsValid()
    {
        var parcelId = Guid.NewGuid();
        var code = _pickupCodeService.Code;
        var delegation = new PickupDelegation
        {
            Id = Guid.NewGuid(),
            ParcelId = parcelId,
            DelegatePhone = "+38166548752",
            QrCodeHash = _pickupCodeService.Hash(code),
            Status = PickupDelegationStatus.Active,
            FailedAttempts = 0,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1),
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20)
        };

        await _repository.AddAsync(delegation, CancellationToken.None);

        var result = await _service.ValidateAndUseQrCodeAsync(
            new ValidateDelegationQrDto
            {
                ParcelId = parcelId,
                QrCode = code
            }, CancellationToken.None);

        Assert.False(result.IsFailure);

        var updatedDelegation = await _repository.GetByParcelIdAsync(parcelId, CancellationToken.None);
        Assert.NotNull(updatedDelegation);
        Assert.Equal(PickupDelegationStatus.Used, updatedDelegation.Status);
        Assert.NotNull(updatedDelegation.UsedAt);
    }
}
