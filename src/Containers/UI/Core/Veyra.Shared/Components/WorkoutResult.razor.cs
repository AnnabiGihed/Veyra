namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Progress;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Tells the person right after a workout what they did and what went better than before.
/// </summary>
public sealed partial class WorkoutResult
{
	#region Parameters
	/// <summary>
	/// Gets or sets the saved workout compared with the ones before it.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public WorkoutSummary Summary { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets the names of the exercises.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseChooser Chooser { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets what happens when the person has read it.
	/// </summary>
	[Parameter]
	public EventCallback Closed { get; set; }
	#endregion
}
