namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Edits the planned sets of an exercise in a table, with every number in reach at once. A planned set cannot
///               be ticked; the running workout uses <see cref="GymSet"/>.
/// </summary>
public sealed partial class PlannedSets
{
	#region Parameters
	/// <summary>
	/// Gets or sets the exercise whose sets are planned.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public DraftExercise Exercise { get; set; } = default!; // Required, so every parent sets it.

	/// <summary>
	/// Gets or sets the name of the exercise, which names the table.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the callback for the exercise with changed sets.
	/// </summary>
	[Parameter]
	public EventCallback<DraftExercise> Changed { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Passes the changed values of a set on.
	/// </summary>
	/// <param name="index">The position of the set.</param>
	/// <param name="values">The new values.</param>
	/// <returns>A task that completes when the parent handled them.</returns>
	private Task ChangeAsync(int index, ExerciseSet values) => Changed.InvokeAsync(Exercise.ChangeSet(index, values));
	#endregion
}
