namespace ParcelBox.Application.Enums;

public enum PickupDelegationError
{
    None = 0,
    ParcelNotFound = 1,
    ParcelNotStored = 2,
    DelegationAlreadyExists = 3,
    DelegationNotFound = 4,
    DelegationExpired = 5,
    DelegationRevoked = 6,
    DelegationLocked = 7,
    DelegationAlreadyUsed = 8,
    InvalidQrCode = 9,
    InvalidPhoneNumber = 10,
    PersistenceUnavailable = 11
}
