namespace Veyra.Application.Features.Scheduling;

using System.Security.Cryptography;
using System.Text.Json;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the inputs of one calculation and identifies their versions.
/// </summary>
/// <param name="Settings">The sleep and work settings.</param>
/// <param name="ProfileVersion">The version of the profile.</param>
/// <param name="Tasks">The active routine tasks; empty while routines are off.</param>
/// <param name="Changes">The overrides by date.</param>
/// <param name="Zone">The home zone.</param>
/// <param name="IncludesRoutines">Whether routines are on.</param>
public sealed record PlanningInputs(
	SleepSettings Settings,
	int ProfileVersion,
	IReadOnlyList<RoutineTask> Tasks,
	IReadOnlyDictionary<DateOnly, DayChange> Changes,
	TimeZoneInfo Zone,
	bool IncludesRoutines)
{
	#region Public Methods
	/// <summary>
	/// Plans one date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The plan of the date.</returns>
	public DayPlan Plan(DateOnly date) =>
		DayPlanner.Plan(new DayPlannerInput(date, Settings, EffectiveOf(date), EffectiveOf(date.AddDays(-1)), Tasks, Zone));

	/// <summary>
	/// Plans the window that starts on a date.
	/// </summary>
	/// <param name="start">The first date.</param>
	/// <returns>The window.</returns>
	public ProposalWindow Window(DateOnly start) =>
		new(Zone.Id, [.. Enumerable.Range(0, ScheduleProposal.WindowDays).Select(offset => Plan(start.AddDays(offset)))], Versions(start));

	/// <summary>
	/// Identifies the inputs of the window that starts on a date.
	/// </summary>
	/// <param name="start">The first date.</param>
	/// <returns>The versions.</returns>
	public ProposalInputs Versions(DateOnly start)
	{
		var first = start.AddDays(-1);
		var last = start.AddDays(ScheduleProposal.WindowDays - 1);
		var content = new
		{
			Zone = Zone.Id,
			IncludesRoutines,
			Tasks = Tasks.OrderBy(task => task.Id.Value)
				.Select(task => new { task.Id, task.Name, task.Category, task.DurationMinutes, task.IsRequired, task.Placement, task.Days, task.DependsOnId, task.Position }),
			Changes = Changes.Where(change => change.Key >= first && change.Key <= last)
				.OrderBy(change => change.Key)
				.Select(change => new { Date = change.Key, change.Value }),
		};
		return new ProposalInputs(ProfileVersion, Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(content))));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Applies the holiday rule and the override to a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The work of the date.</returns>
	private EffectiveDay EffectiveOf(DateOnly date) =>
		EffectiveDay.Resolve(date, Settings.HoursOf(date.DayOfWeek), Changes.GetValueOrDefault(date));
	#endregion
}
