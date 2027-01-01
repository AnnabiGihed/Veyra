namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the reminder choices.
/// </summary>
/// <param name="QuietFrom">The start of the quiet hours.</param>
/// <param name="QuietTo">The end of the quiet hours.</param>
/// <param name="DailyBudget">The most reminders a day.</param>
/// <param name="Categories">The choices of every kind.</param>
/// <param name="Version">The version to send with a change.</param>
public sealed record NotificationSettingsView(
	TimeOnly? QuietFrom,
	TimeOnly? QuietTo,
	int DailyBudget,
	IReadOnlyList<CategoryPreference> Categories,
	int Version)
{
	#region Public Methods
	/// <summary>
	/// Repeats the saved choices for a request. A kind that is left out of a request goes back to its default, so a change
	/// of anything else has to send them all.
	/// </summary>
	/// <returns>One choice for every saved kind.</returns>
	public IReadOnlyList<CategoryChoiceRequest> ToChoices() =>
		Categories.Select(saved => new CategoryChoiceRequest(saved.Category, saved.IsEnabled, saved.IsGrouped)).ToList();

	/// <summary>
	/// Repeats the saved choices for a request, with one kind switched on or off.
	/// </summary>
	/// <param name="category">The kind that changes.</param>
	/// <param name="isEnabled">Whether its reminders are delivered.</param>
	/// <returns>One choice for every saved kind and for <paramref name="category"/>.</returns>
	public IReadOnlyList<CategoryChoiceRequest> ToChoicesWith(ReminderCategory category, bool isEnabled)
	{
		var isGrouped = Categories.Any(saved => saved.Category == category && saved.IsGrouped);
		return [.. ToChoices().Where(choice => choice.Category != category), new CategoryChoiceRequest(category, isEnabled, isGrouped)];
	}
	#endregion
}
