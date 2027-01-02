namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a saved routine with what it contains, and starts it with one tap.
/// </summary>
public sealed partial class RoutineCard
{
	#region Constants
	/// <summary>
	/// The drawings that fit next to the start button on a small phone.
	/// </summary>
	private const int ShownDrawings = 3;
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the routine.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public GymRoutineView Routine { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets the names of the exercises.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseChooser Chooser { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets when it was last done, or <see langword="null"/> when that is not known.
	/// </summary>
	[Parameter]
	public DateOnly? LastDone { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether it is the turn of this routine.
	/// </summary>
	[Parameter]
	public bool IsNext { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether its start button is the one that stands out.
	/// </summary>
	[Parameter]
	public bool IsPrimary { get; set; }

	/// <summary>
	/// Gets or sets what happens when the person starts it.
	/// </summary>
	[Parameter]
	public EventCallback Started { get; set; }
	#endregion
}
