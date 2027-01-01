namespace Veyra.Domain.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reports the limits a planned day cannot keep, each with ways out. It never changes a time.
/// </summary>
internal static class PlanConflictDetector
{
	#region Constants
	/// <summary>
	/// The hour from which a latest bedtime means the evening before the plan date.
	/// </summary>
	private const int Noon = 12;
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds the conflicts and suggestions to a day with an alarm.
	/// </summary>
	/// <param name="day">The planned day.</param>
	/// <param name="input">The inputs of the day.</param>
	/// <param name="wakeLocal">The calculated local wake time.</param>
	/// <returns>The annotated day.</returns>
	public static DayPlan Annotate(DayPlan day, DayPlannerInput input, DateTime wakeLocal)
	{
		var conflicts = new List<PlanConflict>();
		var suggestions = new List<PlanSuggestion>();
		var early = MinutesBeforeEarliestWake(input, wakeLocal);
		if (early > 0)
		{
			conflicts.Add(PlanConflict.EarliestWakeExceeded);
			suggestions.AddRange(Relieve(PlanConflict.EarliestWakeExceeded, day, input, DayPart.Morning));
			suggestions.Add(new PlanSuggestion(PlanConflict.EarliestWakeExceeded, PlanSuggestionKind.KeepAsIs, null, early));
		}

		if (IsAfterLatestBedtime(day, input))
		{
			// Going to bed after the preferred time still gives the full sleep need, so keeping the plan costs no sleep.
			conflicts.Add(PlanConflict.LatestBedtimeExceeded);
			suggestions.Add(new PlanSuggestion(PlanConflict.LatestBedtimeExceeded, PlanSuggestionKind.KeepAsIs, null, 0));
		}

		var overlap = EveningOverlapMinutes(day, input);
		if (overlap > 0)
		{
			conflicts.Add(PlanConflict.EveningOverlap);
			suggestions.AddRange(Relieve(PlanConflict.EveningOverlap, day, input, DayPart.Evening));
			suggestions.Add(new PlanSuggestion(PlanConflict.EveningOverlap, PlanSuggestionKind.KeepAsIs, null, overlap));
		}

		return day with { Conflicts = conflicts, Suggestions = suggestions };
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Measures how far the wake time is before the earliest wake.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <param name="wakeLocal">The wake time.</param>
	/// <returns>The minutes; zero or less when the limit holds.</returns>
	private static int MinutesBeforeEarliestWake(DayPlannerInput input, DateTime wakeLocal) =>
		input.Settings.EarliestWake is { } earliest ? (int)(input.Date.ToDateTime(earliest) - wakeLocal).TotalMinutes : 0;

	/// <summary>
	/// Checks lights-out against the latest bedtime.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <param name="input">The inputs.</param>
	/// <returns><see langword="true"/> when lights-out is later.</returns>
	private static bool IsAfterLatestBedtime(DayPlan day, DayPlannerInput input)
	{
		if (input.Settings.LatestBedtime is not { } latest || day.LightsOutAtUtc is not { } lightsOut)
		{
			return false;
		}

		var date = latest.Hour >= Noon ? input.Date.AddDays(-1) : input.Date;
		return LocalTimeResolver.ToLocal(lightsOut, input.Zone) > date.ToDateTime(latest);
	}

	/// <summary>
	/// Measures how long before arriving home the evening routine would start.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <param name="input">The inputs.</param>
	/// <returns>The minutes; zero or less without overlap.</returns>
	private static int EveningOverlapMinutes(DayPlan day, DayPlannerInput input)
	{
		var previous = input.PreviousDay;
		var eveningStart = day.Tasks.FirstOrDefault(task => task.Placement == DayPart.Evening)?.StartAtUtc ?? day.WindDownAtUtc;
		if (eveningStart is not { } start || !previous.IsWorking || previous.End is not { } end)
		{
			return 0;
		}

		var commute = previous.Location == WorkLocation.OnSite ? input.Settings.CommuteMinutes + previous.ExtraCommuteMinutes : 0;
		var home = LocalTimeResolver.Resolve(input.Date.AddDays(-1).ToDateTime(end).AddMinutes(commute), input.Zone).AtUtc;
		return (int)(home - start).TotalMinutes;
	}

	/// <summary>
	/// Suggests moving flexible or optional tasks and dropping optional ones from a crowded part of the day.
	/// </summary>
	/// <param name="conflict">The conflict.</param>
	/// <param name="day">The day.</param>
	/// <param name="input">The inputs, which know which tasks may be done in either part.</param>
	/// <param name="part">The crowded part.</param>
	/// <returns>The suggestions.</returns>
	private static IEnumerable<PlanSuggestion> Relieve(PlanConflict conflict, DayPlan day, DayPlannerInput input, DayPart part)
	{
		var flexible = input.Tasks.Where(task => task.Placement == RoutinePlacement.Either).Select(task => task.Id.Value).ToHashSet();
		var crowded = day.Tasks.Where(task => task.Placement == part).ToList();
		foreach (var task in crowded.Where(task => !task.IsRequired || flexible.Contains(task.TaskId)))
		{
			yield return new PlanSuggestion(conflict, PlanSuggestionKind.MoveTask, task.TaskId, task.DurationMinutes);
		}

		var optional = crowded.Where(task => !task.IsRequired).Sum(task => task.DurationMinutes);
		if (optional > 0)
		{
			yield return new PlanSuggestion(conflict, PlanSuggestionKind.DropOptionalTasks, null, optional);
		}
	}
	#endregion
}
