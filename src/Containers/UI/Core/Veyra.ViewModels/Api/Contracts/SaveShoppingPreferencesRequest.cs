namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the shopping choices.
/// </summary>
/// <param name="ShoppingDay">The preferred day.</param>
/// <param name="ShoppingTime">The preferred time.</param>
/// <param name="StoreIds">The preferred stores.</param>
/// <param name="Channel">The preferred sales channel.</param>
/// <param name="IsEveningSummaryOn">Whether an evening summary is wanted.</param>
/// <param name="EveningSummaryTime">When the evening summary is sent, in the home time zone.</param>
/// <param name="IsLocationReminderOn">Whether the phone may remind near a store.</param>
/// <param name="ExpectedVersion">The version that was read; 0 before the first save.</param>
public sealed record SaveShoppingPreferencesRequest(
	DayOfWeek ShoppingDay,
	TimeOnly ShoppingTime,
	IReadOnlyList<Guid> StoreIds,
	SalesChannel Channel,
	bool IsEveningSummaryOn,
	TimeOnly EveningSummaryTime,
	bool IsLocationReminderOn,
	int ExpectedVersion);
