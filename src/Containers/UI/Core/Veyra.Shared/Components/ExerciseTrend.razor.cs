namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows the best set of an exercise and, once opened, how the best set went from visit to visit.
/// </summary>
public sealed partial class ExerciseTrend
{
	#region Constants
	/// <summary>
	/// The visits shown next to each other.
	/// </summary>
	private const int ShownVisits = 12;
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the exercise.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseProgress Exercise { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets the name to show.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Name { get; set; } = string.Empty;
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether the visits are shown.
	/// </summary>
	private bool isOpen;

	/// <summary>
	/// The position of the chosen visit, or <see langword="null"/> for the latest.
	/// </summary>
	private int? chosen;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens or closes the visits.
	/// </summary>
	private void Toggle() => isOpen = !isOpen;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Draws the visits as bars. The latest always has a date.
	/// </summary>
	/// <param name="latest">The visits with the value of their best set.</param>
	/// <returns>The bars.</returns>
	private IReadOnlyList<ChartBar> BarsOf(IReadOnlyList<(ExerciseTime Time, decimal Value)> latest) =>
	[
		.. latest.Select((item, index) => new ChartBar(
			item.Value,
			$"{Day(item.Time.Visit.Date)}: {SetText.Of(Words, item.Time.Best)}",
			(latest.Count - 1 - index) % BarChart.BarsPerLabel == 0 ? item.Time.Visit.Date.ToString("d/M", Words.Culture) : null)),
	];
	#endregion
}
