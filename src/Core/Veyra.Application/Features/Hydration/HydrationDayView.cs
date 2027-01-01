namespace Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One day of water.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Target">The target.</param>
/// <param name="TotalMl">What was drunk.</param>
/// <param name="RemainingMl">What is left; never negative.</param>
/// <param name="Entries">The drinks.</param>
/// <param name="NextReminders">The coming reminders, only for today.</param>
public sealed record HydrationDayView(
	DateOnly Date,
	HydrationTarget Target,
	int TotalMl,
	int RemainingMl,
	IReadOnlyList<WaterEntryView> Entries,
	IReadOnlyList<TimeOnly> NextReminders);
