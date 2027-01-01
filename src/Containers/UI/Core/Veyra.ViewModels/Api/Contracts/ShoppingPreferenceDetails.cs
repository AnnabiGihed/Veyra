namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes how a person likes to shop.
/// </summary>
/// <param name="ShoppingDay">The usual weekday.</param>
/// <param name="ShoppingTime">The usual time.</param>
/// <param name="StoreIds">The preferred stores.</param>
/// <param name="Channel">The channel prices are compared in.</param>
/// <param name="IsEveningSummaryOn">Whether to summarise in the evening.</param>
/// <param name="EveningSummaryTime">When the evening summary is sent, in the home time zone.</param>
/// <param name="IsLocationReminderOn">Whether the phone reminds near a store. The server never stores a location.</param>
/// <param name="IsValid">Whether every value is within its limits.</param>
public sealed record ShoppingPreferenceDetails(
	DayOfWeek ShoppingDay,
	TimeOnly ShoppingTime,
	IReadOnlyList<Guid> StoreIds,
	SalesChannel Channel,
	bool IsEveningSummaryOn,
	TimeOnly EveningSummaryTime,
	bool IsLocationReminderOn,
	bool IsValid);
