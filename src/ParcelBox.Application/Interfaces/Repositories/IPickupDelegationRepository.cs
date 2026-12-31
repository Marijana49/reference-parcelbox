using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Service;

public interface IPickupDelegationRepository
{
    Task<PickupDelegation?> GetByIdAsync(Guid delegationId, CancellationToken cancellationToken);
    Task<PickupDelegation?> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken);
    Task<PickupDelegation?> GetByQrCodeHashAsync(string codeHash, CancellationToken cancellationToken);
    Task<bool> ExistsForParcelAsync(Guid parcelId, CancellationToken cancellationToken);
    Task AddAsync(PickupDelegation delegation, CancellationToken cancellationToken);
    Task UpdateAsync(PickupDelegation delegation, CancellationToken cancellationToken);
}
