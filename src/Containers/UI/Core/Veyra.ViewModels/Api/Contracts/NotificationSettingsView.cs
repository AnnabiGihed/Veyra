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
	int Version);
