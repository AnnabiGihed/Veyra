namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the sleep lost by going to bed at a given moment while the alarm stays as it is.
/// </summary>
/// <param name="Date">The date of the next alarm.</param>
/// <param name="WakeAtUtc">The unchanged alarm.</param>
/// <param name="LightsOutAtUtc">The planned lights-out.</param>
/// <param name="LostSleepMinutes">The minutes of sleep lost against the plan.</param>
/// <param name="RemainingSleepMinutes">The planned sleep that is still possible.</param>
public sealed record LateNight(DateOnly Date, DateTimeOffset WakeAtUtc, DateTimeOffset? LightsOutAtUtc, int LostSleepMinutes, int RemainingSleepMinutes)
{
	#region Factory Methods
	/// <summary>
	/// Measures the loss against the next alarm.
	/// </summary>
	/// <param name="days">The confirmed days.</param>
	/// <param name="at">The moment of going to bed.</param>
	/// <returns>The impact, or <see langword="null"/> when no alarm follows.</returns>
	public static LateNight? At(IEnumerable<DayPlan> days, DateTimeOffset at)
	{
		ArgumentNullException.ThrowIfNull(days);
		var next = days.Where(day => day.WakeAtUtc > at).OrderBy(day => day.WakeAtUtc).FirstOrDefault();
		if (next?.WakeAtUtc is not { } wake)
		{
			return null;
		}

		var late = next.LightsOutAtUtc is { } lightsOut ? Math.Max(0, (int)(at - lightsOut).TotalMinutes) : 0;
		var lost = Math.Min(late, next.SleepMinutes);
		return new LateNight(next.Date, wake, next.LightsOutAtUtc, lost, next.SleepMinutes - lost);
	}
	#endregion
}
