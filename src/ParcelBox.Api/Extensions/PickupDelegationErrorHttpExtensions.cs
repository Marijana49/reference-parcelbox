using ParcelBox.Application.Enums;

namespace ParcelBox.Api.Extensions;

internal static class PickupDelegationErrorHttpExtensions
{
    public static IResult ToProblemResult(this PickupDelegationError error)
    {
        return error switch
        {
            PickupDelegationError.ParcelNotFound => ProblemResults.Create(error, 404, "Parcel was not found."),
            PickupDelegationError.InvalidPhoneNumber => ProblemResults.Create(error, 400, "Delegate phone number is invalid."),
            PickupDelegationError.DelegationAlreadyExists => ProblemResults.Create(error, 409, "An active delegation already exists for this parcel."),
            PickupDelegationError.DelegationNotFound => ProblemResults.Create(error, 404, "Delegation was not found."),
            PickupDelegationError.DelegationRevoked => ProblemResults.Create(error, 409, "Delegation has been revoked."),
            PickupDelegationError.DelegationLocked => ProblemResults.Create(error, 409, "Delegation is locked after too many failed attempts."),
            PickupDelegationError.DelegationAlreadyUsed => ProblemResults.Create(error, 409, "Delegation has already been used."),
            PickupDelegationError.DelegationExpired => ProblemResults.Create(error, 409, "Delegation has expired."),
            PickupDelegationError.InvalidQrCode => ProblemResults.Create(error, 400, "QR code is invalid."),
            PickupDelegationError.PersistenceUnavailable => ProblemResults.Create(error, 503, "Database operation failed. Try again later."),
            _ => ProblemResults.Create(error, 500, "The operation could not be completed.")
        };
    }
}
