namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person chose for water tracking.
/// </summary>
/// <param name="OverrideTargetMl">The own target, if set.</param>
/// <param name="QuickAmountsMl">The amounts of the quick buttons.</param>
/// <param name="WakingFrom">The start of the waking hours.</param>
/// <param name="WakingTo">The end of the waking hours.</param>
/// <param name="RemindersEnabled">Whether the phone reminds to drink.</param>
/// <param name="MaxRemindersPerDay">The most reminders a day.</param>
/// <param name="QuietFrom">The start of the quiet hours, if any.</param>
/// <param name="QuietTo">The end of the quiet hours, if any.</param>
public sealed record HydrationDetails(
	int? OverrideTargetMl,
	IReadOnlyList<int> QuickAmountsMl,
	TimeOnly WakingFrom,
	TimeOnly WakingTo,
	bool RemindersEnabled,
	int MaxRemindersPerDay,
	TimeOnly? QuietFrom,
	TimeOnly? QuietTo);
