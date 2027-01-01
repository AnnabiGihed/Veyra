namespace Veyra.ApiService.Features.Shopping;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the shopping choices.
/// </summary>
public sealed record SaveShoppingPreferencesRequest
{
	#region Properties
	/// <summary>
	/// Gets the preferred day.
	/// </summary>
	public required DayOfWeek ShoppingDay { get; init; }

	/// <summary>
	/// Gets the preferred time.
	/// </summary>
	public required TimeOnly ShoppingTime { get; init; }

	/// <summary>
	/// Gets the preferred stores.
	/// </summary>
	public required IReadOnlyList<Guid> StoreIds { get; init; }

	/// <summary>
	/// Gets the preferred sales channel.
	/// </summary>
	public required SalesChannel Channel { get; init; }

	/// <summary>
	/// Gets a value indicating whether an evening summary is wanted.
	/// </summary>
	public required bool IsEveningSummaryOn { get; init; }

	/// <summary>
	/// Gets the time of the summary.
	/// </summary>
	public required TimeOnly EveningSummaryTime { get; init; }

	/// <summary>
	/// Gets a value indicating whether the phone may remind near a store.
	/// </summary>
	public required bool IsLocationReminderOn { get; init; }

	/// <summary>
	/// Gets the version that was read; 0 before the first save.
	/// </summary>
	public required int ExpectedVersion { get; init; }
	#endregion
}
