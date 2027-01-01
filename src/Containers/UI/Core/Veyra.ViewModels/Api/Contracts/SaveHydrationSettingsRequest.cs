namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the water settings.
/// </summary>
/// <param name="OverrideTargetMl">The own target.</param>
/// <param name="QuickAmountsMl">The amounts in millilitres offered as one-tap buttons.</param>
/// <param name="WakingFrom">The start of the waking hours.</param>
/// <param name="WakingTo">The end of the waking hours.</param>
/// <param name="RemindersEnabled">Whether the phone reminds to drink.</param>
/// <param name="MaxRemindersPerDay">The most reminders a day.</param>
/// <param name="QuietFrom">The start of the quiet hours.</param>
/// <param name="QuietTo">The end of the quiet hours.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveHydrationSettingsRequest(
	int? OverrideTargetMl,
	IReadOnlyList<int> QuickAmountsMl,
	TimeOnly WakingFrom,
	TimeOnly WakingTo,
	bool RemindersEnabled,
	int MaxRemindersPerDay,
	TimeOnly? QuietFrom,
	TimeOnly? QuietTo,
	int ExpectedVersion);
