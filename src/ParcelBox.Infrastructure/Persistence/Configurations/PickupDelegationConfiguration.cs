using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Infrastructure.Persistence.Configurations;  

internal sealed class PickupDelegationConfiguration : IEntityTypeConfiguration<PickupDelegation>
{
    public void Configure(EntityTypeBuilder<PickupDelegation> entity)
    {        
        entity.ToTable("pickup_delegations");
        entity.HasKey(delegation => delegation.Id);
        entity.HasIndex(delegation => delegation.ParcelId).IsUnique();

        entity.Property(delegation => delegation.DelegatePhone).HasMaxLength(20);
        entity.Property(delegation => delegation.QrCodeHash).HasMaxLength(64);

        entity.Property(delegation => delegation.CreatedAt).HasConversion(new DateTimeOffsetToBinaryConverter());
        entity.Property(delegation => delegation.ExpiresAt).HasConversion(new DateTimeOffsetToBinaryConverter());
        entity.Property(delegation => delegation.RevokedAt).HasConversion(new DateTimeOffsetToBinaryConverter());
        entity.Property(delegation => delegation.UsedAt).HasConversion(new DateTimeOffsetToBinaryConverter());
    }
}
