namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Retail;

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
/// <param name="EveningSummaryTime">The time of the summary.</param>
/// <param name="IsLocationReminderOn">Whether the phone reminds near a store. The server never stores a location.</param>
public sealed record ShoppingPreferenceDetails(
	DayOfWeek ShoppingDay,
	TimeOnly ShoppingTime,
	IReadOnlyList<Guid> StoreIds,
	SalesChannel Channel,
	bool IsEveningSummaryOn,
	TimeOnly EveningSummaryTime,
	bool IsLocationReminderOn)
{
	#region Constants
	/// <summary>
	/// The largest number of preferred stores.
	/// </summary>
	public const int MaximumStores = 10;

	/// <summary>
	/// The local hour of the shopping reminder until the account chooses one.
	/// </summary>
	private const int DefaultShoppingHour = 10;

	/// <summary>
	/// The local hour of the summary until the account chooses one.
	/// </summary>
	private const int DefaultSummaryHour = 18;
	#endregion

	#region Static Instances
	/// <summary>
	/// Gets the choices before the person saves any.
	/// </summary>
	public static ShoppingPreferenceDetails Default { get; } = new(
		ShoppingDay: DayOfWeek.Saturday,
		ShoppingTime: new TimeOnly(DefaultShoppingHour, 0),
		StoreIds: [],
		Channel: SalesChannel.Shelf,
		IsEveningSummaryOn: false,
		EveningSummaryTime: new TimeOnly(DefaultSummaryHour, 0),
		IsLocationReminderOn: false);
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether every value is within its limits.
	/// </summary>
	public bool IsValid =>
		Enum.IsDefined(ShoppingDay)
		&& Enum.IsDefined(Channel)
		&& StoreIds is { Count: <= MaximumStores }
		&& StoreIds.Distinct().Count() == StoreIds.Count;
	#endregion
}
