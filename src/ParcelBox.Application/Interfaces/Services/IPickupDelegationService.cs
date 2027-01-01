using ParcelBox.Application.Common.Results;
using ParcelBox.Application.DTOs.PickupDelegations;
using ParcelBox.Application.Enums;

namespace ParcelBox.Application.Interfaces.Services;

public interface IPickupDelegationService
{
    Task<Result<DelegationCreatedDto, PickupDelegationError>> CreateDelegationAsync(CreateDelegationRequestDto dto, CancellationToken cancellationToken);
    Task<Result<DelegationCreatedDto, PickupDelegationError>> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken);
    Task<Result<PickupDelegationError>> RevokeDelegationAsync(Guid delegationId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<Result<ValidateDelegationQrDto, PickupDelegationError>> ValidateAndUseQrCodeAsync(ValidateDelegationQrDto dto, CancellationToken cancellationToken);
 }
 