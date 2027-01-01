namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes how a person wants to be reminded.
/// </summary>
/// <param name="QuietFrom">The start of the quiet hours in local time, or null without quiet hours.</param>
/// <param name="QuietTo">The end of the quiet hours, excluded; it may lie after midnight.</param>
/// <param name="DailyBudget">The most reminders a day, wake alarms not counted.</param>
/// <param name="Categories">The choices per kind; a kind without a choice has its default.</param>
public sealed record NotificationSettingsDetails(
	TimeOnly? QuietFrom,
	TimeOnly? QuietTo,
	int DailyBudget,
	IReadOnlyList<CategoryPreference> Categories)
{
	#region Constants
	/// <summary>
	/// The highest daily number of notifications an account may allow.
	/// </summary>
	public const int MaximumDailyBudget = 20;

	/// <summary>
	/// The daily budget before the person chooses one.
	/// </summary>
	private const int DefaultDailyBudget = 8;

	/// <summary>
	/// The hour the default quiet hours start.
	/// </summary>
	private const int DefaultQuietStartHour = 22;

	/// <summary>
	/// The hour the default quiet hours end.
	/// </summary>
	private const int DefaultQuietEndHour = 7;
	#endregion

	#region Static Instances
	/// <summary>
	/// Gets the choices before the person saves any: quiet at night, every kind on except the weigh-in, nothing grouped.
	/// </summary>
	public static NotificationSettingsDetails Default { get; } = new(
		new TimeOnly(DefaultQuietStartHour, 0),
		new TimeOnly(DefaultQuietEndHour, 0),
		DefaultDailyBudget,
		[]);
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether every value is within its limits.
	/// </summary>
	public bool IsValid =>
		DailyBudget is >= 0 and <= MaximumDailyBudget
		&& QuietFrom.HasValue == QuietTo.HasValue
		&& (QuietFrom is null || QuietFrom != QuietTo)
		&& Categories is not null
		&& Categories.All(choice => choice is not null && Enum.IsDefined(choice.Category))
		&& Categories.Select(choice => choice.Category).Distinct().Count() == Categories.Count;
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the choices for one kind.
	/// </summary>
	/// <param name="category">The kind.</param>
	/// <returns>The saved choice, or the default: on, except the weigh-in, and not grouped.</returns>
	public CategoryPreference PreferenceOf(ReminderCategory category) =>
		Categories.FirstOrDefault(choice => choice.Category == category)
		?? new CategoryPreference(category, category != ReminderCategory.WeighIn, false);
	#endregion
}
