namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Records a gym workout while it goes on: start a routine, tick the sets, save.
/// </summary>
public partial class Gym
{
	#region Constants
	/// <summary>
	/// The address of this screen.
	/// </summary>
	private const string GymPath = "activity/gym";
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the way to the screen of a new routine.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the routine that another screen asked to start, or <see langword="null"/>.
	/// </summary>
	[Parameter]
	public Guid? Routine { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether the person is choosing exercises for the running workout.
	/// </summary>
	private bool isAdding;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		if (Routine is null)
		{
			await base.OnInitializedAsync();
			return;
		}

		Model.Requested = Routine;
		await base.OnInitializedAsync();

		// Going back to this address later must not start the routine a second time.
		Navigation.NavigateTo(GymPath, replace: true);
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the address that starts a routine.
	/// </summary>
	/// <param name="routine">The identifier of the routine.</param>
	/// <returns>The address within the app.</returns>
	public static string StartPathOf(Guid routine) => $"{GymPath}/start/{routine}";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Adds the chosen exercises to the running workout.
	/// </summary>
	/// <param name="exercises">The exercises, in order.</param>
	/// <returns>A task that completes when they are saved on the phone.</returns>
	private Task AddAsync(IReadOnlyList<DraftExercise> exercises)
	{
		isAdding = false;
		return Model.AddAsync(exercises, Cancel);
	}

	/// <summary>
	/// Opens or closes the guide of an exercise.
	/// </summary>
	/// <param name="code">The exercise, or <see langword="null"/> to close it.</param>
	private void Explain(string? code) => Model.Chooser.Explained = code;

	/// <summary>
	/// Saves a ready workout as a routine and opens it.
	/// </summary>
	/// <param name="workout">The ready workout.</param>
	/// <returns>A task that completes when the routine opens or the reason why not is shown.</returns>
	private async Task SaveReadyAsync(WorkoutView workout) => Open(await Model.SaveReadyAsync(workout, Cancel));

	/// <summary>
	/// Saves an earlier workout as a routine and opens it.
	/// </summary>
	/// <param name="workout">The earlier workout.</param>
	/// <returns>A task that completes when the routine opens or the reason why not is shown.</returns>
	private async Task SavePastAsync(PastWorkout workout) =>
		Open(await Model.SavePastAsync(workout, F("Routine.PastName", StartedOn(workout)), Cancel));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens a routine that was saved.
	/// </summary>
	/// <param name="routine">The routine, or <see langword="null"/> when saving failed.</param>
	private void Open(Guid? routine)
	{
		if (routine is { } id)
		{
			Navigation.NavigateTo(GymRoutine.PathOf(id));
		}
	}

	/// <summary>
	/// Writes the day of an earlier workout.
	/// </summary>
	/// <param name="workout">The workout.</param>
	/// <returns>The day in the time zone of the phone, where it was done.</returns>
	private string StartedOn(PastWorkout workout) => Day(DateOnly.FromDateTime(workout.StartedAtUtc.ToLocalTime().DateTime));
	#endregion
}
