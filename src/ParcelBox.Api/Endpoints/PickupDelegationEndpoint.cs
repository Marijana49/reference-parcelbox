using ParcelBox.Api.Extensions;
using ParcelBox.Application.DTOs.PickupDelegations;
using ParcelBox.Application.Interfaces.Services;

namespace ParcelBox.Api.Endpoints;

public static class PickupDelegationEndpoint
{
    public static IEndpointRouteBuilder MapPickupDelegationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/delegations", CreateAsync)
        .WithTags("PickupDelegation");

        endpoints.MapGet("/api/delegations/{parcelId:guid}", GetByParcelIdAsync)
        .WithTags("PickupDelegation");

        endpoints.MapPost("/api/delegations/{delegationId:guid}/revoke", RevokeDelegationAsync)
        .WithTags("PickupDelegation");

        endpoints.MapPost("/api/delegations/validate", ValidateAndUseQrCodeAsync)
        .WithTags("PickupDelegation");

        return endpoints;
    }

    private static async Task<IResult> CreateAsync(CreateDelegationRequestDto dto, IPickupDelegationService service, CancellationToken cancellationToken)
    {
        var result = await service.CreateDelegationAsync(dto, cancellationToken);

        return result.IsFailure
            ? result.Error.ToProblemResult()
            : Results.Ok(result.Value);
    }

    private static async Task<IResult> GetByParcelIdAsync(Guid parcelId, IPickupDelegationService service, CancellationToken cancellationToken)
    {
        var result = await service.GetByParcelIdAsync(parcelId, cancellationToken);

        return result.IsFailure
            ? result.Error.ToProblemResult()
            : Results.Ok(result.Value);
    }

    private static async Task<IResult> RevokeDelegationAsync(Guid delegationId, IPickupDelegationService service, CancellationToken cancellationToken)
    {
        var result = await service.RevokeDelegationAsync(delegationId, DateTimeOffset.UtcNow, cancellationToken);

        return result.IsFailure
            ? result.Error.ToProblemResult()
            : Results.Ok(new { status = "revoked"});
    }

    private static async Task<IResult> ValidateAndUseQrCodeAsync(ValidateDelegationQrDto dto, IPickupDelegationService service, CancellationToken cancellationToken)
    {
        var result = await service.ValidateAndUseQrCodeAsync(dto, cancellationToken);

        return result.IsFailure
            ? result.Error.ToProblemResult()
            : Results.Ok(result.Value);
    }
}
