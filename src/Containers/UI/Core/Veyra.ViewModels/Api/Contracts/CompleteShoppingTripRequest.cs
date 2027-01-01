namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the end of a shopped trip.
/// </summary>
/// <param name="ExpectedVersion">The version that was read.</param>
/// <param name="ActualTotalEur">The amount paid.</param>
/// <param name="AddToPantry">Whether the bought lines go to the pantry.</param>
public sealed record CompleteShoppingTripRequest(
	int ExpectedVersion,
	decimal? ActualTotalEur,
	bool AddToPantry);
