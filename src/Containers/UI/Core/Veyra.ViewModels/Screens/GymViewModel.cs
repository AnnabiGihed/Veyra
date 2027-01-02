namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Runs a gym workout: start from a routine, a ready or a past one, tick the sets, and save it. It works without a
///               connection, because gyms often have none.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="drafts">Keeps the running workout.</param>
/// <param name="submitter">Hands over the finished workout.</param>
/// <param name="guides">What is known about the exercises.</param>
public sealed class GymViewModel(ScreenServices services, IDraftStore drafts, DraftSubmitter submitter, ExerciseGuides guides) : WorkoutScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The shortest workout in minutes the server accepts.
	/// </summary>
	public const int MinimumMinutes = 5;

	/// <summary>
	/// The longest workout in minutes the server accepts.
	/// </summary>
	public const int MaximumMinutes = 300;

	/// <summary>
	/// The past workouts offered to repeat.
	/// </summary>
	private const int ShownWorkouts = 3;

	/// <summary>
	/// The seconds one tap adds to a rest.
	/// </summary>
	private const int ExtraRestSeconds = 15;
	#endregion

	#region Fields
	/// <summary>
	/// The exercises and ready workouts of the server; empty until they were read once.
	/// </summary>
	private ExerciseListView list = new([], []);

	/// <summary>
	/// The set the person opened, or <see langword="null"/> to show the first one that is not done.
	/// </summary>
	private (int Exercise, int Set)? opened;

	/// <summary>
	/// When each routine was last done; a routine that is not known to be done is missing.
	/// </summary>
	private IReadOnlyDictionary<Guid, DateOnly> lastDates = new Dictionary<Guid, DateOnly>();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the running workout, or <see langword="null"/> before one is started.
	/// </summary>
	public WorkoutDraft? Draft { get; private set; }

	/// <summary>
	/// Gets the exercises to choose from.
	/// </summary>
	public ExerciseChooser Chooser { get; } = new(services.Localizer, guides);

	/// <summary>
	/// Gets the routines the person saved.
	/// </summary>
	public IReadOnlyList<GymRoutineView> Routines { get; private set; } = [];

	/// <summary>
	/// Gets the last workouts, newest first.
	/// </summary>
	public IReadOnlyList<PastWorkout> Recent { get; private set; } = [];

	/// <summary>
	/// Gets the ready workouts.
	/// </summary>
	public IReadOnlyList<WorkoutView> Workouts => list.Workouts;

	/// <summary>
	/// Gets or sets the duration the person chose, or <see langword="null"/> for the time since the start.
	/// </summary>
	public int? Minutes { get; set; }

	/// <summary>
	/// Gets the whole minutes since the workout was started.
	/// </summary>
	public int ElapsedMinutes => Draft?.ElapsedMinutesAt(Services.Clock.GetUtcNow()) ?? 0;

	/// <summary>
	/// Gets a value indicating whether the person is asked to confirm that the workout is thrown away.
	/// </summary>
	public bool IsDiscarding { get; private set; }

	/// <summary>
	/// Gets the number of sets that are ticked.
	/// </summary>
	public int DoneSets => Draft?.Exercises.Sum(exercise => exercise.Sets.Count(set => set.IsDone)) ?? 0;

	/// <summary>
	/// Gets the number of sets of the running workout, ticked or not.
	/// </summary>
	public int PlannedSets => Draft?.Exercises.Sum(exercise => exercise.Sets.Count) ?? 0;

	/// <summary>
	/// Gets the routine whose turn it is, or <see langword="null"/> while there is nothing to choose between or workouts
	/// could not be read.
	/// </summary>
	public GymRoutineView? Next { get; private set; }

	/// <summary>
	/// Gets or sets the routine that another screen asked to start, or <see langword="null"/>. It starts with the next load.
	/// </summary>
	public Guid? Requested { get; set; }

	/// <summary>
	/// Gets what the person did in the workout they just saved, or <see langword="null"/>.
	/// </summary>
	public WorkoutSummary? Summary { get; private set; }
	#endregion

	#region Running A Workout
	/// <summary>
	/// Finds when a routine was last done.
	/// </summary>
	/// <param name="routine">The routine.</param>
	/// <returns>The date, or <see langword="null"/> when it is not known to be done.</returns>
	public DateOnly? FindLastDate(GymRoutineView routine)
	{
		ArgumentNullException.ThrowIfNull(routine);
		return lastDates.TryGetValue(routine.Id, out var date) ? date : null;
	}

	/// <summary>
	/// Starts a workout without exercises.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task StartEmptyAsync(CancellationToken cancellationToken) => StartAsync([], cancellationToken);

	/// <summary>
	/// Starts a ready workout with the weights of the last time.
	/// </summary>
	/// <param name="workout">The ready workout.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task StartReadyAsync(WorkoutView workout, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(workout);
		return StartAsync(Chooser.PrepareReady(workout), cancellationToken);
	}

	/// <summary>
	/// Starts a routine as it was planned, with the weights of the last time.
	/// </summary>
	/// <param name="routine">The routine.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task StartRoutineAsync(GymRoutineView routine, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(routine);
		var exercises = routine.Exercises
			.Where(exercise => Enum.IsDefined(exercise.Measure))
			.Select(exercise => DraftExercise.Create(
				exercise.Code,
				exercise.Name,
				exercise.Measure,
				null,
				exercise.SetsAfter(Chooser.FindLast(exercise.Code, exercise.Name, exercise.Measure))) with
			{ RestSeconds = exercise.RestSeconds });
		return StartAsync([.. exercises], cancellationToken);
	}

	/// <summary>
	/// Starts a workout equal to an earlier one.
	/// </summary>
	/// <param name="workout">The earlier workout.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task RepeatAsync(PastWorkout workout, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(workout);
		var exercises = workout.Exercises
			.Where(exercise => Enum.IsDefined(exercise.Measure))
			.Select(exercise => DraftExercise.Create(exercise.Code, exercise.Name, exercise.Measure, null, exercise.Sets));
		return StartAsync([.. exercises], cancellationToken);
	}

	/// <summary>
	/// Adds exercises to the running workout, as many as it has room for.
	/// </summary>
	/// <param name="exercises">The exercises, in order.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are saved on the phone.</returns>
	public async Task AddAsync(IReadOnlyList<DraftExercise> exercises, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(exercises);
		var room = WorkoutDraft.MaximumExercises - (Draft?.Exercises.Count ?? 0);
		await UpdateAsync(workout => workout with { Exercises = [.. workout.Exercises, .. exercises.Take(room)] }, cancellationToken).ConfigureAwait(false);
		if (exercises.Count > room)
		{
			Say("Gym.TooMany", isProblem: true);
		}
	}

	/// <summary>
	/// Changes one exercise of the running workout.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <param name="change">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task ChangeAsync(int index, Func<DraftExercise, DraftExercise> change, CancellationToken cancellationToken) =>
		UpdateAsync(workout => workout.Change(index, change), cancellationToken);

	/// <summary>
	/// Ticks or unticks a set. A ticked set closes, the next one opens, and the rest of the exercise begins.
	/// </summary>
	/// <param name="exercise">The position of the exercise.</param>
	/// <param name="set">The position of the set.</param>
	/// <param name="isDone">Whether it was done.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task MarkAsync(int exercise, int set, bool isDone, CancellationToken cancellationToken)
	{
		opened = isDone ? null : (exercise, set);
		var now = Services.Clock.GetUtcNow();
		return UpdateAsync(
			workout => workout.Change(exercise, current => current.MarkSet(set, isDone)) with
			{
				RestEndsAtUtc = isDone && workout.Exercises[exercise].RestSeconds is { } rest ? now.AddSeconds(rest) : null,
			},
			cancellationToken);
	}

	/// <summary>
	/// Rests a little longer.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task ExtendRestAsync(CancellationToken cancellationToken) =>
		UpdateAsync(workout => workout with { RestEndsAtUtc = workout.RestEndsAtUtc?.AddSeconds(ExtraRestSeconds) }, cancellationToken);

	/// <summary>
	/// Ends the rest.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task EndRestAsync(CancellationToken cancellationToken) =>
		UpdateAsync(workout => workout with { RestEndsAtUtc = null }, cancellationToken);

	/// <summary>
	/// Removes an exercise from the running workout.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task RemoveAsync(int index, CancellationToken cancellationToken)
	{
		opened = null;
		return UpdateAsync(workout => workout.Remove(index), cancellationToken);
	}

	/// <summary>
	/// Shows the values of a set for a change.
	/// </summary>
	/// <param name="exercise">The position of the exercise.</param>
	/// <param name="set">The position of the set.</param>
	public void Open(int exercise, int set)
	{
		opened = (exercise, set);
		Notify();
	}

	/// <summary>
	/// Tells whether the values of a set are shown: the one the person opened, or else the first that is not done.
	/// </summary>
	/// <param name="exercise">The position of the exercise.</param>
	/// <param name="set">The position of the set.</param>
	/// <returns><see langword="true"/> for one set at most.</returns>
	public bool IsOpen(int exercise, int set)
	{
		if (opened is { } chosen)
		{
			return chosen == (exercise, set);
		}

		var next = Draft?.Exercises
			.SelectMany((item, position) => item.Sets.Select((current, index) => (Exercise: position, Set: index, current.IsDone)))
			.FirstOrDefault(item => !item.IsDone, (Exercise: -1, Set: -1, IsDone: false));
		return next is { } first && first.Exercise == exercise && first.Set == set;
	}
	#endregion

	#region Ending A Workout
	/// <summary>
	/// Saves the ticked sets. What was not ticked is left out.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the workout waits to be sent.</returns>
	public async Task FinishAsync(CancellationToken cancellationToken)
	{
		if (Draft is not { } draft)
		{
			return;
		}

		var done = draft.Exercises.Select(exercise => exercise.ToDone()).Where(exercise => exercise.Sets.Count > 0).ToList();
		var minutes = Minutes ?? ElapsedMinutes;
		if (FindProblem(done, minutes) is { } problem)
		{
			Say(problem, isProblem: true);
			return;
		}

		// A workout entered afterwards began before the draft; one that was forgotten ended long before now.
		var now = Services.Clock.GetUtcNow();
		var latestStart = now.AddMinutes(-minutes);
		var earliest = draft.StartedAtUtc < latestStart ? draft.StartedAtUtc : latestStart;

		// Whole seconds, because the database rounds finer ones and the workout would no longer equal its own history.
		var start = earliest.AddTicks(-(earliest.Ticks % TimeSpan.TicksPerSecond));
		var request = new LogSessionRequest(
			ActivityKind.Strength, minutes, start, MeasurementSource.Manual, null, null, draft.OperationId, now, done);
		if (!await UpdateAsync(workout => workout with { Finished = request }, cancellationToken).ConfigureAwait(false))
		{
			return;
		}

		var outcome = await submitter.SubmitAsync(cancellationToken).ConfigureAwait(false);
		if (!DraftSubmitter.IsStored(outcome))
		{
			Say($"Outbox.{outcome}", isProblem: true);
			return;
		}

		Minutes = null;
		opened = null;
		var visit = ToVisit(request, await HomeZoneAsync(cancellationToken).ConfigureAwait(false));
		Summary = new WorkoutSummary(visit, [], 0);
		await Services.Outbox.ReplayAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);

		// With workouts missing, a set could be called a new best although an earlier one was better.
		Summary = IsLogComplete ? Log.Summarize(visit, Today) : Summary;
		Notify();
	}

	/// <summary>
	/// Closes the summary of the saved workout.
	/// </summary>
	public void CloseSummary()
	{
		Summary = null;
		Notify();
	}

	/// <summary>
	/// Asks whether the workout may be thrown away.
	/// </summary>
	public void AskDiscard()
	{
		IsDiscarding = true;
		Notify();
	}

	/// <summary>
	/// Keeps the workout after all.
	/// </summary>
	public void KeepWorkout()
	{
		IsDiscarding = false;
		Notify();
	}

	/// <summary>
	/// Throws the workout away.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is gone.</returns>
	public async Task DiscardAsync(CancellationToken cancellationToken)
	{
		IsDiscarding = false;
		opened = null;
		Minutes = null;
		if (await StoreAsync(state => state with { Workout = null }, cancellationToken).ConfigureAwait(false) && !IsLogRead)
		{
			// The log was left out while the workout was running.
			await LoadAsync(cancellationToken).ConfigureAwait(false);
		}
	}
	#endregion

	#region Saving As A Routine
	/// <summary>
	/// Saves a ready workout as a routine the person can change.
	/// </summary>
	/// <param name="workout">The ready workout.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new routine, or <see langword="null"/> when it was not saved.</returns>
	public Task<Guid?> SaveReadyAsync(WorkoutView workout, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(workout);
		return SaveRoutineAsync(workout.Name, Chooser.PrepareReady(workout).Select(exercise => exercise.ToPlanned()), cancellationToken);
	}

	/// <summary>
	/// Saves an earlier workout as a routine.
	/// </summary>
	/// <param name="workout">The earlier workout.</param>
	/// <param name="name">The name to start with.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new routine, or <see langword="null"/> when it was not saved.</returns>
	public Task<Guid?> SavePastAsync(PastWorkout workout, string name, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(workout);
		var exercises = workout.Exercises
			.Where(exercise => Enum.IsDefined(exercise.Measure))
			.Select(exercise => new PlannedExercise(exercise.Code, exercise.Name, exercise.Measure, [.. exercise.Sets.Take(PlannedExercise.MaximumSets)], null));
		return SaveRoutineAsync(name, exercises, cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		// The screen can show the week before the log is read, so the date comes first.
		Today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		await submitter.SubmitAsync(cancellationToken).ConfigureAwait(false);
		Draft = (await drafts.ReadAsync(cancellationToken).ConfigureAwait(false)).Workout;
		list = await ReadAsync(Endpoints.GymExercises(), cancellationToken).ConfigureAwait(false) ?? list;
		if (State == ScreenState.FeatureOff)
		{
			return;
		}

		var history = await ReadAsync(Endpoints.GymHistory(), cancellationToken).ConfigureAwait(false);
		var waiting = await ReadWaitingAsync(cancellationToken).ConfigureAwait(false);
		var past = history?.Sessions.Select(session => new PastWorkout(session.StartedAtUtc, session.Exercises ?? [])) ?? [];

		// A workout whose answer got lost is both waiting and in the history until it is sent again.
		Recent = [.. waiting.Select(visit => new PastWorkout(visit.StartedAtUtc, visit.Exercises)).Concat(past).Where(workout => workout.Exercises.Count > 0).DistinctBy(workout => workout.StartedAtUtc).Take(ShownWorkouts)];
		var waitingTimes = waiting.SelectMany(
			workout => workout.Exercises,
			(workout, exercise) => new LastExerciseView(workout.Date, exercise, workout.StartedAtUtc));
		Chooser.Fill(list.Exercises, [.. waitingTimes, .. history?.Exercises ?? []]);
		Routines = await ReadAsync(Endpoints.GymRoutines(), cancellationToken).ConfigureAwait(false) ?? Routines;
		await StartRequestedAsync(cancellationToken).ConfigureAwait(false);
		if (Draft is null)
		{
			await ReadProgressAsync(cancellationToken).ConfigureAwait(false);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the last year for the week and the order of the routines.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is read.</returns>
	private async Task ReadProgressAsync(CancellationToken cancellationToken)
	{
		// Starting a workout does not wait for a year of history.
		if (State == ScreenState.Loading)
		{
			ShowContent();
		}

		await ReadLogAsync(cancellationToken).ConfigureAwait(false);
		var known = IsLogComplete ? Log : WorkoutLog.Empty;
		lastDates = known.FindLastDates(Routines);
		Next = Routines.Count > 1 && IsLogComplete ? known.FindNext(Routines) : null;
	}

	/// <summary>
	/// Names the first reason why the server would refuse the workout.
	/// </summary>
	/// <param name="done">The exercises with their ticked sets.</param>
	/// <param name="minutes">The duration.</param>
	/// <returns>The key of the message, or <see langword="null"/>.</returns>
	private static string? FindProblem(List<DoneExercise> done, int minutes)
	{
		if (done.Count == 0)
		{
			return "Gym.NothingDone";
		}

		if (!done.TrueForAll(exercise => exercise.Sets.All(set => set.Fits(exercise.Measure))))
		{
			return "Gym.SetInvalid";
		}

		return minutes is < MinimumMinutes or > MaximumMinutes ? "Gym.MinutesRange" : null;
	}

	/// <summary>
	/// Starts a routine that another screen asked for. A workout that is going on stays.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone, or the reason why not is shown.</returns>
	private async Task StartRequestedAsync(CancellationToken cancellationToken)
	{
		if (Requested is not { } routine || State == ScreenState.FeatureOff)
		{
			return;
		}

		Requested = null;
		if (Routines.FirstOrDefault(known => known.Id == routine) is { } found)
		{
			await StartRoutineAsync(found, cancellationToken).ConfigureAwait(false);
		}
		else if (Draft is null && !HasProblem)
		{
			Say("Routine.Gone", isProblem: true);
		}
	}

	/// <summary>
	/// Saves a new routine.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="exercises">The exercises.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new routine, or <see langword="null"/> when it was not saved.</returns>
	private async Task<Guid?> SaveRoutineAsync(string name, IEnumerable<PlannedExercise> exercises, CancellationToken cancellationToken)
	{
		var request = new GymRoutineRequest(name, null, [.. exercises]);
		return (await ChangeAsync(Endpoints.CreateGymRoutine(request), cancellationToken).ConfigureAwait(false)).Value?.Id;
	}

	/// <summary>
	/// Starts a workout, unless one is going on.
	/// </summary>
	/// <param name="exercises">The exercises to begin with.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is saved on the phone.</returns>
	private Task<bool> StartAsync(IReadOnlyList<DraftExercise> exercises, CancellationToken cancellationToken)
	{
		Summary = null;
		var workout = new WorkoutDraft(Guid.CreateVersion7(), Services.Clock.GetUtcNow(), exercises);
		return StoreAsync(state => state.Workout is null ? state with { Workout = workout } : state, cancellationToken);
	}

	/// <summary>
	/// Changes the running workout, unless it is finished already.
	/// </summary>
	/// <param name="change">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is saved on the phone.</returns>
	private Task<bool> UpdateAsync(Func<WorkoutDraft, WorkoutDraft> change, CancellationToken cancellationToken) => StoreAsync(
		state => state.Workout is { Finished: null } workout ? state with { Workout = change(workout) } : state,
		cancellationToken);

	/// <summary>
	/// Saves a change on the phone and shows it.
	/// </summary>
	/// <param name="change">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is saved.</returns>
	private async Task<bool> StoreAsync(Func<DraftState, DraftState> change, CancellationToken cancellationToken)
	{
		if (await drafts.UpdateAsync(change, cancellationToken).ConfigureAwait(false) is not { } state)
		{
			Say("Outbox.NotStored", isProblem: true);
			return false;
		}

		Draft = state.Workout;
		ClearMessage();
		return true;
	}
	#endregion
}
