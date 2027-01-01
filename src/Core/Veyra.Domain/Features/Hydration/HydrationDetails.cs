namespace Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person chose for water tracking.
/// </summary>
/// <param name="OverrideTargetMl">The own target, if set.</param>
/// <param name="QuickAmountsMl">The amounts of the quick buttons.</param>
/// <param name="WakingFrom">The start of the waking hours.</param>
/// <param name="WakingTo">The end of the waking hours.</param>
/// <param name="RemindersEnabled">Whether reminders are on.</param>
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
	TimeOnly? QuietTo)
{
	#region Static Instances
	/// <summary>
	/// Gets the choices before a person made any.
	/// </summary>
	public static HydrationDetails Default { get; } = new(null, [250, 500], new TimeOnly(7, 0), new TimeOnly(22, 0), false, 6, null, null);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the chosen waking hours with those of a planned day; quiet hours stay.
	/// </summary>
	/// <param name="wake">The wake time of the day.</param>
	/// <param name="windDown">The start of the wind-down that follows, which may lie after midnight.</param>
	/// <returns>The choices for that day, or these choices when both times are equal and describe no window.</returns>
	public HydrationDetails AwakeBetween(TimeOnly wake, TimeOnly windDown) =>
		wake == windDown ? this : this with { WakingFrom = wake, WakingTo = windDown };
	#endregion
}
