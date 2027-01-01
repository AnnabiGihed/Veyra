namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Previews the rest of a morning for a person who runs late. It stores nothing and never moves an alarm.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="DroppedTasks">The optional tasks to leave out.</param>
/// <param name="RemainingTasks">The tasks still to do, required ones always included.</param>
/// <param name="ExpectedLeaveAtUtc">The expected departure, or <see langword="null"/> without commute.</param>
/// <param name="ExpectedArrivalAtUtc">The expected arrival at work, or <see langword="null"/> on a free day.</param>
/// <param name="IsOnTime">Whether the person still arrives before work starts.</param>
public sealed record LateMorning(
	DateOnly Date,
	IReadOnlyList<PlannedTask> DroppedTasks,
	IReadOnlyList<PlannedTask> RemainingTasks,
	DateTimeOffset? ExpectedLeaveAtUtc,
	DateTimeOffset? ExpectedArrivalAtUtc,
	bool IsOnTime)
{
	#region Factory Methods
	/// <summary>
	/// Recalculates a morning. The spare time absorbs the delay first, then optional tasks are dropped from the last one.
	/// </summary>
	/// <param name="day">The confirmed day.</param>
	/// <param name="completed">The tasks already done.</param>
	/// <param name="minutesLate">How far behind the person is.</param>
	/// <returns>The preview.</returns>
	public static LateMorning Preview(DayPlan day, IReadOnlySet<Guid> completed, int minutesLate)
	{
		ArgumentNullException.ThrowIfNull(day);
		ArgumentNullException.ThrowIfNull(completed);
		var remaining = day.Tasks.Where(task => task.Placement == DayPart.Morning && !completed.Contains(task.TaskId)).ToList();
		var dropped = new List<PlannedTask>();
		var delay = Math.Max(0, minutesLate - day.MorningSlackMinutes);
		while (delay > 0 && NextToDrop(remaining) is { } task)
		{
			remaining.Remove(task);
			dropped.Add(task);
			delay = Math.Max(0, delay - task.DurationMinutes);
		}

		return Outcome(day, dropped, remaining, delay);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the last optional task that no remaining task depends on.
	/// </summary>
	/// <param name="remaining">The tasks still to do.</param>
	/// <returns>The task, or <see langword="null"/>.</returns>
	private static PlannedTask? NextToDrop(List<PlannedTask> remaining) =>
		remaining.FindLast(task => !task.IsRequired && !remaining.Exists(other => other.DependsOnTaskId == task.TaskId));

	/// <summary>
	/// Derives departure and arrival from the delay that is left.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <param name="dropped">The dropped tasks.</param>
	/// <param name="remaining">The remaining tasks.</param>
	/// <param name="delay">The minutes that nothing absorbs.</param>
	/// <returns>The preview.</returns>
	private static LateMorning Outcome(DayPlan day, List<PlannedTask> dropped, List<PlannedTask> remaining, int delay)
	{
		var leave = day.LeaveAtUtc?.AddMinutes(delay);
		var arrival = leave?.AddMinutes(day.CommuteMinutes) ?? day.WorkStartAtUtc?.AddMinutes(delay);
		var onTime = day.WorkStartAtUtc is not { } start || arrival <= start;
		return new LateMorning(day.Date, dropped, remaining, leave, arrival, onTime);
	}
	#endregion
}
