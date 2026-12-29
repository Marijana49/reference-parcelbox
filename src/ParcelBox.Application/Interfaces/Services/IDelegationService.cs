using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Services.Services;

public interface IDelegationService
{
    Task<PickupDelegation?> GetByIdAsync(Guid delegationId, CancellationToken cancellationToken);
    Task<PickupDelegation?> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken);
    Task<PickupDelegation?> GetByCodeHashAsync(string codeHash, CancellationToken cancellationToken);
    Task<bool> ExistsForParcelAsync(Guid parcelId, CancellationToken cancellationToken);
    Task AddAsync(PickupDelegation delegation, CancellationToken cancellationToken);
    Task UpdateAsync(PickupDelegation delegation, CancellationToken cancellationToken);
}