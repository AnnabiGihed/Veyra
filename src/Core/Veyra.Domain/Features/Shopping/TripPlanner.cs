namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Chooses the day and time of a shopping trip.
/// </summary>
public static class TripPlanner
{
	#region Constants
	/// <summary>
	/// The number of days in a week.
	/// </summary>
	private const int DaysPerWeek = 7;

	/// <summary>
	/// How many minutes before the store closes a trip is still proposed, at the latest.
	/// </summary>
	private const int MinutesBeforeClosing = 30;

	/// <summary>
	/// The room a trip before work leaves until work starts.
	/// </summary>
	private const int MinutesBeforeWork = 30;
	#endregion

	#region Public Methods
	/// <summary>
	/// Suggests a trip.
	/// </summary>
	/// <param name="inputs">The facts.</param>
	/// <returns>The suggestion.</returns>
	public static TripSuggestion Plan(TripInputs inputs)
	{
		ArgumentNullException.ThrowIfNull(inputs);
		var today = DateOnly.FromDateTime(inputs.Now);
		var wanted = Wanted(inputs, today);
		var first = inputs.FirstPerishableUse;
		var isEarlier = first < wanted;
		var target = isEarlier && first is { } use ? Later(use, today) : wanted;
		var trip = Candidates(target, today).Select(date => At(inputs, date)).FirstOrDefault(found => found is not null);
		if (trip is not { } chosen)
		{
			return new TripSuggestion(null, [TripReason.StoreClosed], null);
		}

		List<TripReason> reasons = [isEarlier ? TripReason.BeforePerishableUse : TripReason.PreferredDay];
		if (chosen.Slot.Date != target)
		{
			reasons = [TripReason.StoreClosed];
		}

		reasons.AddRange(chosen.Reasons);
		var followUp = inputs.IsIncomplete
			? Enumerable.Range(1, DaysPerWeek).Select(offset => At(inputs, chosen.Slot.Date.AddDays(offset))?.Slot).FirstOrDefault(slot => slot is not null)
			: null;
		return new TripSuggestion(chosen.Slot, reasons, followUp);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the next usual shopping day that is not yet over.
	/// </summary>
	/// <param name="inputs">The facts.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The date.</returns>
	private static DateOnly Wanted(TripInputs inputs, DateOnly today)
	{
		var ahead = ((int)inputs.PreferredDay - (int)today.DayOfWeek + DaysPerWeek) % DaysPerWeek;
		var isOver = ahead == 0 && TimeOnly.FromDateTime(inputs.Now) > inputs.PreferredTime;
		return today.AddDays(isOver ? DaysPerWeek : ahead);
	}

	/// <summary>
	/// Gives the later of two dates.
	/// </summary>
	/// <param name="date">The first date.</param>
	/// <param name="other">The second date.</param>
	/// <returns>The later date.</returns>
	private static DateOnly Later(DateOnly date, DateOnly other) => date > other ? date : other;

	/// <summary>
	/// Orders the days to try: the target, then earlier days back to today, then the week after.
	/// </summary>
	/// <param name="target">The wanted day.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The days.</returns>
	private static IEnumerable<DateOnly> Candidates(DateOnly target, DateOnly today) =>
		Enumerable.Range(0, target.DayNumber - today.DayNumber + 1).Select(offset => target.AddDays(-offset))
			.Concat(Enumerable.Range(1, DaysPerWeek).Select(offset => target.AddDays(offset)));

	/// <summary>
	/// Gives the time to shop on a date.
	/// </summary>
	/// <param name="inputs">The facts.</param>
	/// <param name="date">The date.</param>
	/// <returns>The slot with the reasons for its time, or nothing when the date does not work.</returns>
	private static (TripSlot Slot, List<TripReason> Reasons)? At(TripInputs inputs, DateOnly date)
	{
		var open = inputs.StoreHours.SelectMany(hours => hours).Where(hours => hours.Day == date.DayOfWeek).ToList();
		var isKnown = inputs.StoreHours.Any(hours => hours.Count > 0);
		if (isKnown && open.Count == 0)
		{
			return null;
		}

		var opening = isKnown ? open.Min(hours => hours.Opens) : TimeOnly.MinValue;
		var latest = isKnown ? open.Max(hours => hours.Closes).AddMinutes(-MinutesBeforeClosing) : TimeOnly.MaxValue;
		var now = TimeOnly.FromDateTime(inputs.Now);
		var floor = date == DateOnly.FromDateTime(inputs.Now) && now > opening ? now : opening;
		return floor > latest ? null : Choose(date, inputs.PreferredTime, inputs.WorkDays.GetValueOrDefault(date), (floor, latest));
	}

	/// <summary>
	/// Picks the time of a day: the preferred one, after work when that falls in work, or before work when nothing else is left.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="preferred">The preferred time.</param>
	/// <param name="work">The working hours of the day.</param>
	/// <param name="window">The first and last time the shop allows.</param>
	/// <returns>The slot with its reasons, or <see langword="null"/>.</returns>
	private static (TripSlot Slot, List<TripReason> Reasons)? Choose(
		DateOnly date,
		TimeOnly preferred,
		TimeSpanOfWork? work,
		(TimeOnly Earliest, TimeOnly Latest) window)
	{
		var isAfterWork = IsAtWork(preferred, work);
		var time = isAfterWork && work is not null ? work.End : preferred;
		var fitted = time < window.Earliest ? window.Earliest : time;
		fitted = fitted > window.Latest ? window.Latest : fitted;
		if (work is null || !IsAtWork(fitted, work))
		{
			List<TripReason> reasons = isAfterWork ? [TripReason.AfterWork] : [];
			if (fitted != time)
			{
				reasons.Add(TripReason.OpeningHours);
			}

			return (new TripSlot(date, fitted), reasons);
		}

		return BeforeWork(date, work, window);
	}

	/// <summary>
	/// Finds a time that leaves room to shop before work starts.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="work">The working hours.</param>
	/// <param name="window">The first and last time the shop allows.</param>
	/// <returns>The slot, or <see langword="null"/>.</returns>
	private static (TripSlot Slot, List<TripReason> Reasons)? BeforeWork(DateOnly date, TimeSpanOfWork work, (TimeOnly Earliest, TimeOnly Latest) window)
	{
		if (work.Start.ToTimeSpan() < TimeSpan.FromMinutes(MinutesBeforeWork))
		{
			return null;
		}

		var time = work.Start.AddMinutes(-MinutesBeforeWork);
		time = time > window.Latest ? window.Latest : time;
		return time < window.Earliest ? null : (new TripSlot(date, time), [TripReason.BeforeWork]);
	}

	/// <summary>
	/// Checks whether a time falls in working hours, also those that run past midnight.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <param name="work">The working hours.</param>
	/// <returns>Whether the person is at work then.</returns>
	private static bool IsAtWork(TimeOnly time, TimeSpanOfWork? work) => work is not null && time.IsBetween(work.Start, work.End);
	#endregion
}
