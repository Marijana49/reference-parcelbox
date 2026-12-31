using ParcelBox.Application.Common.Results;
using ParcelBox.Application.DTOs.PickupDelegations;
using ParcelBox.Application.Enums;

namespace ParcelBox.Application.Interfaces.Services;

public interface IPickupDelegationService
{
    Task<Result<DelegationCreatedDTO, PickupDelegationError>> CreateDelegationAsync(CreateDelegationRequestDto dto, CancellationToken cancellationToken);
    Task<Result<DelegationCreatedDTO, PickupDelegationError>> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken);
    Task<Result<PickupDelegationError>> RevokeDelegationAsync(Guid delegationId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<Result<ValidateDelegationQrDTO, PickupDelegationError>> ValidateAndUseQrCodeAsync(ValidateDelegationQrDTO dto, CancellationToken cancellationToken);
 }
 