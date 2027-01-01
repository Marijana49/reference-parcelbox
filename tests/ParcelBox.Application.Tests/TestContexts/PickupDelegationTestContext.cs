using ParcelBox.Application.Services;
using ParcelBox.Application.Tests.TestDoubles;
using ParcelBox.Domain.Parcels.Models;
using ParcelBox.Domain.PickupDelegations.Models;

namespace ParcelBox.Application.Tests.TestContexts;

internal sealed class PickupDelegationTestContext
{
    public PickupDelegationService Service { get; set; }
    public Parcel Parcel { get; set; }
    public PickupDelegation? Delegation { get; set; }
    public UnitOfWorkFake UnitOfWork { get; set; }
    public PickupDelegationRepositoryFake Repository { get; set; }
    public MessageGatewayFake MessageGateway { get; set; }
    public PickupCodeServiceFake PickupCodeService { get; set; }
    public FixedTimeProvider TimeProvider { get; set; }

    public PickupDelegationTestContext(PickupDelegationService service, Parcel parcel, PickupDelegation? delegation, UnitOfWorkFake unitOfWork, PickupDelegationRepositoryFake repository, MessageGatewayFake messageGateway, PickupCodeServiceFake pickupCodeService, FixedTimeProvider timeProvider)
    {
        Service = service;
        Parcel = parcel;
        Delegation = delegation;
        UnitOfWork = unitOfWork;
        Repository = repository;
        MessageGateway = messageGateway;
        PickupCodeService = pickupCodeService;
        TimeProvider = timeProvider;   
    }
}
