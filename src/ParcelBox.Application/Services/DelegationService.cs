using ParcelBox.Application.Services.Services;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Interfaces.Services;

public class DelegationService : IDelegationService
{
    public Task AddAsync(PickupDelegation delegation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsForParcelAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PickupDelegation?> GetByCodeHashAsync(string codeHash, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PickupDelegation?> GetByIdAsync(Guid delegationId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PickupDelegation?> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(PickupDelegation delegation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}