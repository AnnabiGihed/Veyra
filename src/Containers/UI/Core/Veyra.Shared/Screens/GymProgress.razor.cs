namespace Veyra.Shared.Screens;

using Veyra.Shared.Components;
using Veyra.ViewModels.Progress;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Follows the gym week by week and month by month, visit by visit and exercise by exercise.
/// </summary>
public partial class GymProgress
{
	#region Constants
	/// <summary>
	/// The exercises shown before the person asks for all.
	/// </summary>
	private const int FirstExercises = 8;
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether every exercise is shown.
	/// </summary>
	private bool showsAll;
	#endregion

	#region Properties
	/// <summary>
	/// Gets how the start of a period is written under its bar.
	/// </summary>
	private string DateFormat => Model.Span == ProgressSpan.Month ? "MMM" : "d/M";

	/// <summary>
	/// Gets the last periods as bars. The current one always has a date.
	/// </summary>
	private IReadOnlyList<ChartBar> PeriodBars =>
	[
		.. Model.Periods.Select((period, index) => new ChartBar(
			period.TotalOf(Model.Figure),
			$"{ProgressText.NameOf(Words, Model.Span, period)}: {Value(period)}",
			(Model.Periods.Count - 1 - index) % BarChart.BarsPerLabel == 0 ? period.First.ToString(DateFormat, Words.Culture) : null)),
	];
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes the shown figure of a period.
	/// </summary>
	/// <param name="period">The period.</param>
	/// <returns>The total with its unit.</returns>
	private string Value(ProgressPeriod period) => ProgressText.Of(Words, Model.Figure, period.TotalOf(Model.Figure));

	/// <summary>
	/// Writes a visit on one line.
	/// </summary>
	/// <param name="visit">The visit.</param>
	/// <returns>The day, the duration and the number of sets.</returns>
	private string Describe(WorkoutVisit visit)
	{
		var title = $"{Day(visit.Date)} · {F("Common.Minutes", visit.Minutes)}";
		return visit.Sets == 0 ? title : $"{title} · {F("Routine.Sets", visit.Sets)}";
	}
	#endregion
}
