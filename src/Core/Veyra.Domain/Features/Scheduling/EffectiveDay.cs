namespace Veyra.Domain.Features.Scheduling;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the work of one date after holidays and the override are applied to the usual week.
/// </summary>
/// <param name="Location">Where the person works; <see cref="WorkLocation.None"/> on a free day.</param>
/// <param name="Start">The local start of work, or <see langword="null"/> on a free day.</param>
/// <param name="End">The local end of work, or <see langword="null"/> when unknown.</param>
/// <param name="ExtraCommuteMinutes">The extra commute of a disruption.</param>
/// <param name="AllowsOptionalTasks">Whether optional routine tasks are planned.</param>
/// <param name="Reasons">The codes that explain the day.</param>
public sealed record EffectiveDay(
	WorkLocation Location,
	TimeOnly? Start,
	TimeOnly? End,
	int ExtraCommuteMinutes,
	bool AllowsOptionalTasks,
	IReadOnlyList<PlanReason> Reasons)
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the person works.
	/// </summary>
	public bool IsWorking => Location != WorkLocation.None && Start is not null;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Applies the holiday rule and the override of a date to the usual hours. A holiday is free unless the override is work on
	/// a holiday.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="usual">The usual hours of its weekday.</param>
	/// <param name="change">The override of the date, or <see langword="null"/>.</param>
	/// <returns>The work of the date.</returns>
	public static EffectiveDay Resolve(DateOnly date, WorkHours usual, DayChange? change)
	{
		ArgumentNullException.ThrowIfNull(usual);
		if (BelgianHolidays.IsHoliday(date))
		{
			return change?.Kind == DayOverrideKind.WorkOnHoliday
				? Work(usual, change.StartTime ?? usual.Start, usual.Location, PlanReason.WorkOnHoliday)
				: Free(change?.Kind == DayOverrideKind.Sick, PlanReason.Holiday);
		}

		return change is null ? Usual(usual) : Changed(usual, change);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Applies an override on an ordinary date.
	/// </summary>
	/// <param name="usual">The usual hours.</param>
	/// <param name="change">The override.</param>
	/// <returns>The work of the date.</returns>
	private static EffectiveDay Changed(WorkHours usual, DayChange change) => change.Kind switch
	{
		DayOverrideKind.Leave => Free(false, PlanReason.Leave),
		DayOverrideKind.Sick => Free(true, PlanReason.Sick),
		DayOverrideKind.OffWork => Free(false, PlanReason.OffWork),
		DayOverrideKind.RemoteWork => Work(usual, change.StartTime ?? usual.Start, WorkLocation.Remote, null),
		DayOverrideKind.EarlyStart => Work(usual, change.StartTime, usual.Location, PlanReason.EarlyStart),
		DayOverrideKind.LateStart => Work(usual, change.StartTime, usual.Location, PlanReason.LateStart),
		DayOverrideKind.Disruption => Disrupted(usual, change.ExtraCommuteMinutes),
		_ => Usual(usual),
	};

	/// <summary>
	/// Adds a longer commute to the usual day.
	/// </summary>
	/// <param name="usual">The usual hours.</param>
	/// <param name="extraMinutes">The extra commute.</param>
	/// <returns>The work of the date.</returns>
	private static EffectiveDay Disrupted(WorkHours usual, int extraMinutes)
	{
		var day = Usual(usual);
		return day.Location == WorkLocation.OnSite
			? day with { ExtraCommuteMinutes = extraMinutes, Reasons = [.. day.Reasons, PlanReason.Disruption] }
			: day;
	}

	/// <summary>
	/// Gives the usual day.
	/// </summary>
	/// <param name="usual">The usual hours.</param>
	/// <returns>The work of the date.</returns>
	private static EffectiveDay Usual(WorkHours usual) =>
		usual.Location == WorkLocation.None ? Free(false, PlanReason.FreeDay) : Work(usual, usual.Start, usual.Location, null);

	/// <summary>
	/// Gives a working day. A weekday without usual work counts as on site.
	/// </summary>
	/// <param name="usual">The usual hours.</param>
	/// <param name="start">The start of work, or <see langword="null"/> when none is known.</param>
	/// <param name="location">The usual or changed location.</param>
	/// <param name="cause">The reason besides the location, or <see langword="null"/>.</param>
	/// <returns>The work of the date, or a free day when no start is known.</returns>
	private static EffectiveDay Work(WorkHours usual, TimeOnly? start, WorkLocation location, PlanReason? cause)
	{
		if (start is null)
		{
			return Free(false, PlanReason.FreeDay);
		}

		var place = location == WorkLocation.None ? WorkLocation.OnSite : location;
		var reason = place == WorkLocation.Remote ? PlanReason.RemoteWork : PlanReason.OnSiteWork;
		PlanReason[] reasons = cause is { } code ? [reason, code] : [reason];
		return new EffectiveDay(place, start, usual.End, 0, true, reasons);
	}

	/// <summary>
	/// Gives a day without work.
	/// </summary>
	/// <param name="isSick">Whether optional tasks are left out.</param>
	/// <param name="reason">Why the day is free.</param>
	/// <returns>The free day.</returns>
	private static EffectiveDay Free(bool isSick, PlanReason reason) => new(WorkLocation.None, null, null, 0, !isSick, [reason]);
	#endregion
}
