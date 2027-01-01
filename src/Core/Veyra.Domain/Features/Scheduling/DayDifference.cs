namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares the alarm of one proposed day with the confirmed plan.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Kind">How it differs.</param>
/// <param name="Minutes">The minutes the alarm moves, negative when earlier; zero otherwise.</param>
public sealed record DayDifference(DateOnly Date, DayDifferenceKind Kind, int Minutes)
{
	#region Factory Methods
	/// <summary>
	/// Compares each proposed day with the confirmed day of the same date.
	/// </summary>
	/// <param name="proposed">The proposed days.</param>
	/// <param name="current">The days of the confirmed plan; empty without a plan.</param>
	/// <returns>One difference per proposed day.</returns>
	public static IReadOnlyList<DayDifference> Between(IReadOnlyList<DayPlan> proposed, IReadOnlyList<DayPlan> current)
	{
		ArgumentNullException.ThrowIfNull(proposed);
		var byDate = current.ToDictionary(day => day.Date);
		return [.. proposed.Select(day => Compare(day, byDate.GetValueOrDefault(day.Date)?.WakeAtUtc))];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Compares one day.
	/// </summary>
	/// <param name="day">The proposed day.</param>
	/// <param name="before">The confirmed wake instant, or <see langword="null"/>.</param>
	/// <returns>The difference.</returns>
	private static DayDifference Compare(DayPlan day, DateTimeOffset? before) => (day.WakeAtUtc, before) switch
	{
		({ } after, { } previous) when after != previous => new(day.Date, DayDifferenceKind.WakeMoved, (int)(after - previous).TotalMinutes),
		({ }, null) => new(day.Date, DayDifferenceKind.Added, 0),
		(null, { }) => new(day.Date, DayDifferenceKind.Removed, 0),
		_ => new(day.Date, DayDifferenceKind.Unchanged, 0),
	};
	#endregion
}
