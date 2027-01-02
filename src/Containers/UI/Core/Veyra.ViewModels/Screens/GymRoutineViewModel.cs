namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Edits one gym routine: its exercises, sets and rests. Nothing changes until it is saved, which needs a connection.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="guides">What is known about the exercises.</param>
public sealed class GymRoutineViewModel(ScreenServices services, ExerciseGuides guides) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The position of the exercise whose sets are shown, or <see langword="null"/> for none.
	/// </summary>
	private int? opened;
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the routine to change, or <see langword="null"/> for a new one. It is set before loading.
	/// </summary>
	public Guid? RoutineId { get; set; }

	/// <summary>
	/// Gets the routine as it is edited, or <see langword="null"/> when it does not exist (any more).
	/// </summary>
	public GymRoutineForm? Form { get; private set; }

	/// <summary>
	/// Gets the exercises to choose from.
	/// </summary>
	public ExerciseChooser Chooser { get; } = new(services.Localizer, guides);

	/// <summary>
	/// Gets the ready workouts a new routine can start from.
	/// </summary>
	public IReadOnlyList<WorkoutView> Workouts { get; private set; } = [];

	/// <summary>
	/// Gets a value indicating whether something was changed and not saved.
	/// </summary>
	public bool HasChanges { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the person is asked to confirm that the routine is deleted.
	/// </summary>
	public bool IsDeleting { get; private set; }
	#endregion

	#region Editing
	/// <summary>
	/// Renames the routine.
	/// </summary>
	/// <param name="name">The new name.</param>
	public void Rename(string? name) => Edit(form => form.Name = name ?? string.Empty);

	/// <summary>
	/// Changes the reminder.
	/// </summary>
	/// <param name="note">The new reminder.</param>
	public void Annotate(string? note) => Edit(form => form.Note = note);

	/// <summary>
	/// Adds exercises, as many as a routine has room for. A single one opens, because its sets are next; of several, the
	/// list stays in sight.
	/// </summary>
	/// <param name="exercises">The exercises, in order.</param>
	public void Add(IReadOnlyList<DraftExercise> exercises)
	{
		ArgumentNullException.ThrowIfNull(exercises);
		if (Form is not { } form)
		{
			return;
		}

		var before = form.Exercises.Count;
		var added = exercises.Take(WorkoutDraft.MaximumExercises - before).Select(exercise => exercise with { Sets = [.. exercise.Sets.Take(PlannedExercise.MaximumSets)] }).ToList();
		opened = added.Count == 1 ? before : null;
		Edit(current => current.Exercises = [.. current.Exercises, .. added]);
		if (added.Count < exercises.Count)
		{
			Say("Gym.TooMany", isProblem: true);
		}
	}

	/// <summary>
	/// Fills the routine from a ready workout, and takes over its name when the routine has none.
	/// </summary>
	/// <param name="workout">The ready workout.</param>
	public void UseReady(WorkoutView workout)
	{
		ArgumentNullException.ThrowIfNull(workout);
		Add(Chooser.PrepareReady(workout));
		if (string.IsNullOrWhiteSpace(Form?.Name))
		{
			Rename(workout.Name);
		}
	}

	/// <summary>
	/// Changes one exercise.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <param name="change">The change.</param>
	public void Change(int index, Func<DraftExercise, DraftExercise> change)
	{
		ArgumentNullException.ThrowIfNull(change);
		Edit(form => form.Exercises = [.. form.Exercises.Select((exercise, position) => position == index ? change(exercise) : exercise)]);
	}

	/// <summary>
	/// Moves an exercise one place up. The one that is open stays open at its new place.
	/// </summary>
	/// <param name="index">The position of the exercise, from 1 because the first one cannot move up.</param>
	public void MoveUp(int index)
	{
		if (opened == index)
		{
			opened = index - 1;
		}
		else if (opened == index - 1)
		{
			opened = index;
		}

		Edit(form =>
		{
			var exercises = form.Exercises.ToList();
			(exercises[index - 1], exercises[index]) = (exercises[index], exercises[index - 1]);
			form.Exercises = exercises;
		});
	}

	/// <summary>
	/// Moves an exercise one place down.
	/// </summary>
	/// <param name="index">The position of the exercise, which is not the last one.</param>
	public void MoveDown(int index) => MoveUp(index + 1);

	/// <summary>
	/// Removes an exercise.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	public void Remove(int index)
	{
		opened = null;
		Edit(form => form.Exercises = [.. form.Exercises.Where((_, position) => position != index)]);
	}

	/// <summary>
	/// Shows the sets of an exercise, or hides them again.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	public void Toggle(int index)
	{
		opened = IsOpen(index) ? null : index;
		Notify();
	}

	/// <summary>
	/// Tells whether the sets of an exercise are shown.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <returns><see langword="true"/> for one exercise at most.</returns>
	public bool IsOpen(int index) => opened == index;
	#endregion

	#region Saving
	/// <summary>
	/// Saves the routine.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when the server has it.</returns>
	public async Task<bool> SaveAsync(CancellationToken cancellationToken)
	{
		if (Form is not { } form || !CanSend(form))
		{
			return false;
		}

		var request = form.ToRequest(form.Name);
		var call = form.Id is { } id
			? Endpoints.UpdateGymRoutine(id, new UpdateGymRoutineRequest(request, form.Version))
			: Endpoints.CreateGymRoutine(request);
		return await SendAsync(call, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Saves what is on the screen as another routine and continues with that one.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the copy is saved or the reason why not is shown.</returns>
	public async Task DuplicateAsync(CancellationToken cancellationToken)
	{
		if (Form is not { } form || !CanSend(form))
		{
			return;
		}

		var name = Localizer.Format("Routine.CopyName", form.Name.Trim());
		var request = form.ToRequest(name[..Math.Min(name.Length, GymRoutineRequest.MaximumNameLength)]);
		if (await SendAsync(Endpoints.CreateGymRoutine(request), cancellationToken).ConfigureAwait(false))
		{
			Say("Routine.Copied", isProblem: false);
		}
	}

	/// <summary>
	/// Asks whether the routine may be deleted.
	/// </summary>
	public void AskDelete()
	{
		IsDeleting = true;
		Notify();
	}

	/// <summary>
	/// Keeps the routine after all.
	/// </summary>
	public void KeepRoutine()
	{
		IsDeleting = false;
		Notify();
	}

	/// <summary>
	/// Deletes the routine. Workouts done with it stay.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is gone.</returns>
	public async Task<bool> DeleteAsync(CancellationToken cancellationToken)
	{
		IsDeleting = false;
		if (Form?.Id is not { } id)
		{
			return false;
		}

		var result = await ChangeAsync(Endpoints.DeleteGymRoutine(id), cancellationToken).ConfigureAwait(false);
		if (result.Error is { IsNotFound: false })
		{
			return false;
		}

		HasChanges = false;
		return true;
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Form is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Form ??= RoutineId is { } id ? await ReadFormAsync(id, cancellationToken).ConfigureAwait(false) : new GymRoutineForm();
		if (Form is null)
		{
			return;
		}

		var list = await ReadAsync(Endpoints.GymExercises(), cancellationToken).ConfigureAwait(false);
		if (State == ScreenState.FeatureOff)
		{
			return;
		}

		var history = await ReadAsync(Endpoints.GymHistory(), cancellationToken).ConfigureAwait(false);
		Workouts = list?.Workouts ?? [];
		Chooser.Fill(list?.Exercises ?? [], history?.Exercises ?? []);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the saved routine. Only an answer of the server proves that it is gone: the copy on the phone can be older than
	/// the routine.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The routine to edit, or <see langword="null"/> when it is gone or could not be read.</returns>
	private async Task<GymRoutineForm?> ReadFormAsync(Guid id, CancellationToken cancellationToken)
	{
		var routines = await ReadAsync(Endpoints.GymRoutines(), cancellationToken).ConfigureAwait(false);
		if (routines?.FirstOrDefault(routine => routine.Id == id) is { } saved)
		{
			return GymRoutineForm.From(saved);
		}

		if (IsStale)
		{
			Fail();
		}

		return null;
	}

	/// <summary>
	/// Applies a change to the form and remembers that it is not saved.
	/// </summary>
	/// <param name="change">The change.</param>
	private void Edit(Action<GymRoutineForm> change)
	{
		if (Form is not { } form)
		{
			return;
		}

		change(form);
		HasChanges = true;
		ClearMessage();
	}

	/// <summary>
	/// Tells the person what is missing before anything is sent, and opens the exercise it is about.
	/// </summary>
	/// <param name="form">The routine.</param>
	/// <returns><see langword="true"/> when the server would accept it.</returns>
	private bool CanSend(GymRoutineForm form)
	{
		if (form.FindProblem() is not { } problem)
		{
			return true;
		}

		opened = form.FindInvalidExercise() ?? opened;
		Say(problem, isProblem: true);
		return false;
	}

	/// <summary>
	/// Sends the routine and continues with what the server stored.
	/// </summary>
	/// <param name="call">The call that saves it.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it was saved.</returns>
	private async Task<bool> SendAsync(ApiRequest<GymRoutineView> call, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(call, cancellationToken).ConfigureAwait(false);
		if (result.Error is not null || result.Value is not { } saved)
		{
			return false;
		}

		Form = GymRoutineForm.From(saved);
		RoutineId = saved.Id;
		HasChanges = false;
		opened = null;
		Notify();
		return true;
	}
	#endregion
}
