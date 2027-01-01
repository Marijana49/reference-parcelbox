using ParcelBox.Application.Service;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Tests.TestDoubles;

internal sealed class PickupDelegationRepositoryFake : IPickupDelegationRepository
{
    private readonly List<PickupDelegation> _delegations = [];

    public PickupDelegation? LastAdded { get; private set; }
    public PickupDelegation? LastUpdated { get; private set; }
    public IReadOnlyList<PickupDelegation> PickupDelegations => _delegations.AsReadOnly();

    public Task AddAsync(PickupDelegation pickupDelegation, CancellationToken cancellationToken)
    {
        LastAdded = pickupDelegation;
        _delegations.Add(pickupDelegation);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsForParcelAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        var exists = _delegations.Any(d => d.ParcelId == parcelId);
        return Task.FromResult(exists);
    }

    public Task<PickupDelegation?> GetByIdAsync(Guid delegationId, CancellationToken cancellationToken)
    {
        var delegation = _delegations.FirstOrDefault(d => d.Id == delegationId);
        return Task.FromResult(delegation);
    }

    public Task<PickupDelegation?> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        var delegation = _delegations.FirstOrDefault(d => d.ParcelId == parcelId);
        return Task.FromResult(delegation);
    }

    public Task<PickupDelegation?> GetByQrCodeHashAsync(string codeHash, CancellationToken cancellationToken)
    {
        var delegation = _delegations.FirstOrDefault(d => d.QrCodeHash == codeHash);
        return Task.FromResult(delegation);
    }

    public Task UpdateAsync(PickupDelegation delegation, CancellationToken cancellationToken)
    {
        var index = _delegations.FindIndex(d => d.Id == delegation.Id);
        if (index < 0)
        {
           throw new InvalidOperationException($"Delegation with ID {delegation.Id} not found.");
        }
       
        _delegations[index] = delegation;
        LastUpdated = delegation;
        return Task.CompletedTask;
    }
}
