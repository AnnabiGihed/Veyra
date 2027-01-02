namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows what visits to the gym add up to, next to the period before when there is one.
/// </summary>
public sealed partial class FigureTiles
{
	#region Parameters
	/// <summary>
	/// Gets or sets the visits; one visit alone does not count workouts.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IReadOnlyList<WorkoutVisit> Visits { get; set; } = [];

	/// <summary>
	/// Gets or sets a value indicating whether the number of workouts is shown too.
	/// </summary>
	[Parameter]
	public bool IsPeriod { get; set; }

	/// <summary>
	/// Gets or sets the period to compare with, or <see langword="null"/>.
	/// </summary>
	[Parameter]
	public ProgressPeriod? Before { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the visits as something that adds up.
	/// </summary>
	private ProgressPeriod Total => new(default, default, Visits);

	/// <summary>
	/// Gets the figures to show.
	/// </summary>
	private IEnumerable<ProgressFigure> Shown => Enum.GetValues<ProgressFigure>().Where(figure => IsPeriod || figure != ProgressFigure.Workouts);
	#endregion
}
