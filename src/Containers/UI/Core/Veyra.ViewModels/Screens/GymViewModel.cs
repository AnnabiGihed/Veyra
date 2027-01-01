namespace Veyra.ViewModels.Screens;

using System.Globalization;
using System.Text.Json;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Runs a gym workout: start from a ready or past one, tick the sets, and save it. It works without a
///               connection, because gyms often have none.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="drafts">Keeps the running workout.</param>
/// <param name="submitter">Hands over the finished workout.</param>
public sealed class GymViewModel(ScreenServices services, IDraftStore drafts, DraftSubmitter submitter) : ScreenViewModel(services)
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
	#endregion

	#region Fields
	/// <summary>
	/// The exercises and ready workouts of the server; empty until they were read once.
	/// </summary>
	private ExerciseListView list = new([], []);

	/// <summary>
	/// The last time of each exercise, with workouts that still wait to be sent first.
	/// </summary>
	private List<LastExerciseView> lastTimes = [];

	/// <summary>
	/// The set the person opened, or <see langword="null"/> to show the first one that is not done.
	/// </summary>
	private (int Exercise, int Set)? opened;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the running workout, or <see langword="null"/> before one is started.
	/// </summary>
	public WorkoutDraft? Draft { get; private set; }

	/// <summary>
	/// Gets the last workouts, newest first.
	/// </summary>
	public IReadOnlyList<PastWorkout> Recent { get; private set; } = [];

	/// <summary>
	/// Gets the ready workouts.
	/// </summary>
	public IReadOnlyList<WorkoutView> Workouts => list.Workouts;

	/// <summary>
	/// Gets or sets the part of the body whose exercises are shown.
	/// </summary>
	public BodyArea Area { get; set; } = BodyArea.Chest;

	/// <summary>
	/// Gets or sets the text searched in the names of all exercises.
	/// </summary>
	public string Term { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of an exercise that is not listed.
	/// </summary>
	public string OwnName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets how the exercise that is not listed is measured.
	/// </summary>
	public ExerciseMeasure OwnMeasure { get; set; } = ExerciseMeasure.WeightAndReps;

	/// <summary>
	/// Gets or sets the duration the person chose, or <see langword="null"/> for the time since the start.
	/// </summary>
	public int? Minutes { get; set; }

	/// <summary>
	/// Gets the whole minutes since the workout was started.
	/// </summary>
	public int ElapsedMinutes => Draft is { } draft ? (int)Math.Min((Services.Clock.GetUtcNow() - draft.StartedAtUtc).TotalMinutes, int.MaxValue) : 0;

	/// <summary>
	/// Gets a value indicating whether the person is asked to confirm that the workout is thrown away.
	/// </summary>
	public bool IsDiscarding { get; private set; }

	/// <summary>
	/// Gets the number of sets that are ticked.
	/// </summary>
	public int DoneSets => Draft?.Exercises.Sum(exercise => exercise.Sets.Count(set => set.IsDone)) ?? 0;
	#endregion

	#region Choosing
	/// <summary>
	/// Lists the exercises to choose from: the found ones, or those of the chosen part of the body. Known ones come first.
	/// </summary>
	/// <returns>The exercises this version can measure.</returns>
	public IReadOnlyList<ExerciseView> FindExercises()
	{
		var term = Term.Trim();
		var found = list.Exercises.Where(exercise => term.Length == 0 ? exercise.Area == Area : Contains(exercise.Name, term));
		return
		[
			.. found
				.Where(exercise => Enum.IsDefined(exercise.Measure))
				.OrderByDescending(exercise => FindLast(exercise.Code, null, exercise.Measure) is not null)
				.ThenBy(exercise => exercise.Name, StringComparer.Create(Localizer.Culture, ignoreCase: true)),
		];
	}

	/// <summary>
	/// Names an exercise. One that left the list keeps its code, so that its sets stay visible.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <param name="name">The name the person gave it, or <see langword="null"/>.</param>
	/// <returns>The name to show.</returns>
	public string NameOf(string? code, string? name) =>
		name ?? list.Exercises.FirstOrDefault(exercise => string.Equals(exercise.Code, code, StringComparison.Ordinal))?.Name ?? code ?? string.Empty;
	#endregion

	#region Running A Workout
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
		var exercises = workout.Exercises
			.Select(code => list.Exercises.FirstOrDefault(exercise => string.Equals(exercise.Code, code, StringComparison.Ordinal)))
			.OfType<ExerciseView>()
			.Where(exercise => Enum.IsDefined(exercise.Measure))
			.Select(exercise => Prepare(exercise));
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
	/// Adds a listed exercise with the sets of the last time.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task AddAsync(ExerciseView exercise, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(exercise);
		Term = string.Empty;
		return AddAsync(Prepare(exercise), cancellationToken);
	}

	/// <summary>
	/// Adds an exercise that is not listed.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public async Task AddOwnAsync(CancellationToken cancellationToken)
	{
		var name = OwnName.Trim();
		if (name.Length == 0)
		{
			Say("Common.NameMissing", isProblem: true);
			return;
		}

		await AddAsync(DraftExercise.Create(null, name, OwnMeasure, null, FindLast(null, name, OwnMeasure)?.Sets), cancellationToken).ConfigureAwait(false);
		OwnName = string.Empty;
		Notify();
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
	/// Ticks or unticks a set. A ticked set closes, and the next one opens.
	/// </summary>
	/// <param name="exercise">The position of the exercise.</param>
	/// <param name="set">The position of the set.</param>
	/// <param name="isDone">Whether it was done.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	public Task MarkAsync(int exercise, int set, bool isDone, CancellationToken cancellationToken)
	{
		opened = isDone ? null : (exercise, set);
		return ChangeAsync(exercise, current => current.MarkSet(set, isDone), cancellationToken);
	}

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
		await Services.Outbox.ReplayAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
		Say("Gym.Saved", isProblem: false);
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
		await StoreAsync(state => state with { Workout = null }, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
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
		Recent = [.. waiting.Concat(past).Where(workout => workout.Exercises.Count > 0).DistinctBy(workout => workout.StartedAtUtc).Take(ShownWorkouts)];
		lastTimes =
		[
			.. waiting.SelectMany(workout => workout.Exercises, (workout, exercise) => new LastExerciseView(DateOnly.FromDateTime(workout.StartedAtUtc.UtcDateTime), exercise)),
			.. history?.Exercises ?? [],
		];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Compares without accents and capitals, because people search "developpe" for "développé".
	/// </summary>
	/// <param name="name">The name of an exercise.</param>
	/// <param name="term">The searched text.</param>
	/// <returns><see langword="true"/> when the name contains it.</returns>
	private bool Contains(string name, string term) =>
		Localizer.Culture.CompareInfo.IndexOf(name, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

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
	/// Reads the workouts that still wait to be sent, newest first.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The workouts.</returns>
	private async Task<List<PastWorkout>> ReadWaitingAsync(CancellationToken cancellationToken)
	{
		var actions = await PendingAsync(OfflineActionKind.LogSession, cancellationToken).ConfigureAwait(false);
		return
		[
			.. actions
				.Select(action => action.Body.Deserialize<LogSessionRequest>(ApiJson.Options))
				.OfType<LogSessionRequest>()
				.OrderByDescending(request => request.StartedAtUtc)
				.Select(request => new PastWorkout(request.StartedAtUtc, request.Exercises ?? [])),
		];
	}

	/// <summary>
	/// Finds the last time an exercise was done in the same measure.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <param name="name">The name the person gave it, or <see langword="null"/>.</param>
	/// <param name="measure">How it is measured.</param>
	/// <returns>The exercise, or <see langword="null"/>.</returns>
	private DoneExercise? FindLast(string? code, string? name, ExerciseMeasure measure) => lastTimes
		.Select(last => last.Exercise)
		.FirstOrDefault(exercise => exercise.Measure == measure
			&& string.Equals(exercise.Code, code, StringComparison.Ordinal)
			&& string.Equals(exercise.Name, name, StringComparison.OrdinalIgnoreCase));

	/// <summary>
	/// Prepares a listed exercise with the sets of the last time.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The exercise with no set done.</returns>
	private DraftExercise Prepare(ExerciseView exercise) => DraftExercise.Create(
		exercise.Code, null, exercise.Measure, exercise.Area, FindLast(exercise.Code, null, exercise.Measure)?.Sets);

	/// <summary>
	/// Starts a workout, unless one is going on.
	/// </summary>
	/// <param name="exercises">The exercises to begin with.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is saved on the phone.</returns>
	private Task<bool> StartAsync(IReadOnlyList<DraftExercise> exercises, CancellationToken cancellationToken)
	{
		var workout = new WorkoutDraft(Guid.CreateVersion7(), Services.Clock.GetUtcNow(), exercises);
		return StoreAsync(state => state.Workout is null ? state with { Workout = workout } : state, cancellationToken);
	}

	/// <summary>
	/// Adds an exercise to the running workout.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is saved on the phone.</returns>
	private async Task AddAsync(DraftExercise exercise, CancellationToken cancellationToken)
	{
		if (Draft?.Exercises.Count >= WorkoutDraft.MaximumExercises)
		{
			Say("Gym.TooMany", isProblem: true);
			return;
		}

		await UpdateAsync(workout => workout with { Exercises = [.. workout.Exercises, exercise] }, cancellationToken).ConfigureAwait(false);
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
