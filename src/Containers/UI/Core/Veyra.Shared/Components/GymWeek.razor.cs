namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows on which days of this week the person trained and how many weeks in a row they did.
/// </summary>
public sealed partial class GymWeek
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the workouts that are known.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public WorkoutLog Log { get; set; } = WorkoutLog.Empty;

	/// <summary>
	/// Gets or sets the current date in the home time zone.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public DateOnly Today { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether every workout could be read. Otherwise the week is not shown.
	/// </summary>
	[Parameter]
	public bool IsComplete { get; set; } = true;
	#endregion

	#region Fields
	/// <summary>
	/// The current week.
	/// </summary>
	private ProgressPeriod week = new(default, default, []);

	/// <summary>
	/// The days of this week with a workout.
	/// </summary>
	private HashSet<DateOnly> trained = [];

	/// <summary>
	/// The weeks in a row with a workout.
	/// </summary>
	private int weeksInRow;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the days from Monday to Sunday.
	/// </summary>
	private IEnumerable<DateOnly> Days => Enumerable.Range(0, DaysPerWeek).Select(week.First.AddDays);
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		week = Log.ListPeriods(ProgressSpan.Week, Today, 1)[0];
		trained = [.. week.Visits.Select(visit => visit.Date)];
		weeksInRow = Log.CountWeeksInRow(Today);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Marks a day that was trained, and today.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <returns>The CSS classes.</returns>
	private string ClassOf(DateOnly day) => $"{(trained.Contains(day) ? "vy-trained" : null)} {(day == Today ? "vy-is-today" : null)}".Trim();
	#endregion
}
