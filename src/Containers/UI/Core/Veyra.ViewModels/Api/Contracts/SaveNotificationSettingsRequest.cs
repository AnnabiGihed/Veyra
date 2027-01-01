namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the reminder choices to save.
/// </summary>
/// <param name="ExpectedVersion">The version that was read; 0 before the first save.</param>
/// <param name="QuietFrom">The start of the quiet hours.</param>
/// <param name="QuietTo">The end of the quiet hours.</param>
/// <param name="DailyBudget">The most reminders a day.</param>
/// <param name="Categories">The choices per kind; a kind left out has its default.</param>
public sealed record SaveNotificationSettingsRequest(
	int? ExpectedVersion,
	TimeOnly? QuietFrom,
	TimeOnly? QuietTo,
	int? DailyBudget,
	IReadOnlyList<CategoryChoiceRequest> Categories);
