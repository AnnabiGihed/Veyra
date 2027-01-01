namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the end of a shopped trip.
/// </summary>
public sealed record CompleteShoppingTripRequest
{
	#region Properties
	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public required int ExpectedVersion { get; init; }

	/// <summary>
	/// Gets the amount paid.
	/// </summary>
	public decimal? ActualTotalEur { get; init; }

	/// <summary>
	/// Gets a value indicating whether the bought lines go to the pantry.
	/// </summary>
	public required bool AddToPantry { get; init; }
	#endregion
}
