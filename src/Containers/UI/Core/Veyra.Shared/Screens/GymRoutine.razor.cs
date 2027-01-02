namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Veyra.Shared.Components;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Creates or changes a gym routine, and asks before changes that were not saved are lost.
/// </summary>
public partial class GymRoutine
{
	#region Constants
	/// <summary>
	/// The address of the gym, where a finished change leads.
	/// </summary>
	private const string GymPath = "activity/gym";
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the way back to the gym.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the routine in the address, or <see langword="null"/> for a new one.
	/// </summary>
	[Parameter]
	public Guid? Id { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether the person is choosing exercises for the routine.
	/// </summary>
	private bool isAdding;

	/// <summary>
	/// Tells whether the person asked for the field of the note, which stays hidden while there is none.
	/// </summary>
	private bool isNoting;

	/// <summary>
	/// The address the person wanted to go to without saving, while they are asked.
	/// </summary>
	private string? leavingTo;

	/// <summary>
	/// Tells whether the person agreed to lose the changes.
	/// </summary>
	private bool isLeaving;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override Task OnInitializedAsync()
	{
		Model.RoutineId = Id;
		return base.OnInitializedAsync();
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the address of a routine.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <returns>The address within the app.</returns>
	public static string PathOf(Guid id) => $"{GymPath}/routines/{id}";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Adds the chosen exercises to the routine.
	/// </summary>
	/// <param name="exercises">The exercises, in order.</param>
	private void Add(IReadOnlyList<DraftExercise> exercises)
	{
		isAdding = false;
		Model.Add(exercises);
	}

	/// <summary>
	/// Opens or closes the guide of an exercise.
	/// </summary>
	/// <param name="code">The exercise, or <see langword="null"/> to close it.</param>
	private void Explain(string? code) => Model.Chooser.Explained = code;

	/// <summary>
	/// Saves the routine and returns to the gym, where it can be started.
	/// </summary>
	/// <returns>A task that completes when the gym opens or the reason why not is shown.</returns>
	private async Task SaveAsync()
	{
		if (await Model.SaveAsync(Cancel))
		{
			Navigation.NavigateTo(GymPath, replace: true);
		}
	}

	/// <summary>
	/// Deletes the routine and returns to the gym.
	/// </summary>
	/// <returns>A task that completes when the gym opens or the reason why not is shown.</returns>
	private async Task DeleteAsync()
	{
		if (await Model.DeleteAsync(Cancel))
		{
			Navigation.NavigateTo(GymPath, replace: true);
		}
	}

	/// <summary>
	/// Holds a navigation that would lose changes, and asks.
	/// </summary>
	/// <param name="context">The navigation.</param>
	private void GuardChanges(LocationChangingContext context)
	{
		if (!Model.HasChanges || isLeaving)
		{
			return;
		}

		context.PreventNavigation();
		leavingTo = context.TargetLocation;
	}

	/// <summary>
	/// Continues with the routine.
	/// </summary>
	private void Stay() => leavingTo = null;

	/// <summary>
	/// Leaves without saving.
	/// </summary>
	private void Leave()
	{
		if (leavingTo is { } target)
		{
			isLeaving = true;
			Navigation.NavigateTo(target, replace: true);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes the plan of an exercise in one line: how many sets, what they are and the rest.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The line, in which equal sets appear once.</returns>
	private string Summarize(DraftExercise exercise)
	{
		var sets = exercise.Sets.Select(set => SetText.Of(Words, set.Values)).Where(text => text.Length > 0).Distinct(StringComparer.Ordinal);
		var rest = SetText.Duration(exercise.RestSeconds) is { } duration ? F("Gym.RestLeft", duration) : null;
		return string.Join(" \u00b7 ", new[] { F("Routine.Sets", exercise.Sets.Count), string.Join(", ", sets), rest }.Where(part => !string.IsNullOrEmpty(part)));
	}
	#endregion
}
