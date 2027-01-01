using Microsoft.EntityFrameworkCore;
using ParcelBox.Application.Service;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Infrastructure.Persistence.Repositories;

public class PickupDelegationRepository : IPickupDelegationRepository
{
    private readonly ParcelBoxDbContext _dbContext;

    public PickupDelegationRepository(ParcelBoxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PickupDelegation?> GetByIdAsync(Guid delegationId, CancellationToken cancellationToken)
    {
        return await _dbContext.PickupDelegations.FirstOrDefaultAsync(d => d.Id == delegationId, cancellationToken);
    }

    public async Task<PickupDelegation?> GetByParcelIdAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        return await _dbContext.PickupDelegations.FirstOrDefaultAsync(d => d.ParcelId == parcelId, cancellationToken);
    }

    public async Task<PickupDelegation?> GetByQrCodeHashAsync(string codeHash, CancellationToken cancellationToken)
    {
        return await _dbContext.PickupDelegations.FirstOrDefaultAsync(d => d.QrCodeHash == codeHash, cancellationToken);
    }

    public async Task<bool> ExistsForParcelAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        return await _dbContext.PickupDelegations.AnyAsync(d => d.ParcelId == parcelId, cancellationToken);
    }

    public async Task AddAsync(PickupDelegation delegation, CancellationToken cancellationToken)
    {
        await _dbContext.PickupDelegations.AddAsync(delegation, cancellationToken);
    }

    public Task UpdateAsync(PickupDelegation delegation, CancellationToken cancellationToken)
    {
        _dbContext.PickupDelegations.Update(delegation);
        return Task.CompletedTask;
    }
}
