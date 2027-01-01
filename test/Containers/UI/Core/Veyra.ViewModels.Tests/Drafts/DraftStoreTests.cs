namespace Veyra.ViewModels.Tests.Drafts;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that a workout and a night survive a stop of the app and are sent once.
/// </summary>
public sealed class DraftStoreTests : IDisposable
{
	#region Static Instances
	/// <summary>
	/// When the tests take place.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 19, 0, 0, TimeSpan.Zero);
	#endregion

	#region Fields
	/// <summary>
	/// The file of the drafts.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The signed-in account.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The tested store.
	/// </summary>
	private readonly DraftStore store;

	/// <summary>
	/// The waiting actions.
	/// </summary>
	private readonly OfflineOutbox outbox;

	/// <summary>
	/// The tested hand-over.
	/// </summary>
	private readonly DraftSubmitter submitter;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="DraftStoreTests"/> class with a signed-in phone without drafts.
	/// </summary>
	public DraftStoreTests()
	{
		store = new DraftStore(file, sessions);
		outbox = new OfflineOutbox(new MemoryFile(), new FakeApi(), sessions, new FakeTimeProvider(Now), NullLogger<OfflineOutbox>.Instance);
		submitter = new DraftSubmitter(store, outbox, new FakeLocalizer());
	}
	#endregion

	#region Storing Tests
	/// <summary>
	/// A new store reads what an earlier one wrote.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_AfterRestart_ReturnsDraft()
	{
		await store.UpdateAsync(state => state with { Night = Night() }, default);
		using var restarted = new DraftStore(file, sessions);
		Assert.Equal(Night().BedAtUtc, (await restarted.ReadAsync(default)).Night?.BedAtUtc);
	}

	/// <summary>
	/// Another account does not see the drafts.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_OtherAccount_ReturnsNothing()
	{
		await store.UpdateAsync(state => state with { Night = Night() }, default);
		sessions.AccountId = Guid.NewGuid();
		Assert.Null((await store.ReadAsync(default)).Night);
	}

	/// <summary>
	/// Nothing is kept without an account, and a full phone is reported.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task UpdateAsync_NotPossible_ReturnsNull()
	{
		file.IsFull = true;
		Assert.Null(await store.UpdateAsync(state => state with { Night = Night() }, default));
		file.IsFull = false;
		sessions.State = SessionState.Demo;
		Assert.Null(await store.UpdateAsync(state => state with { Night = Night() }, default));
		Assert.Null(file.Content);
	}

	/// <summary>
	/// Signing out removes the drafts.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ClearAsync_WithDraft_RemovesFile()
	{
		await store.UpdateAsync(state => state with { Night = Night() }, default);
		await store.ClearAsync(default);
		Assert.Null(file.Content);
	}
	#endregion

	#region Handing Over Tests
	/// <summary>
	/// A finished workout and night are queued with their own identifiers and then forgotten.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SubmitAsync_Finished_QueuesAndForgets()
	{
		var (workout, night) = (FinishedWorkout(), FinishedNight());
		await store.UpdateAsync(state => state with { Workout = workout, Night = night }, default);
		Assert.Equal(EnqueueOutcome.Accepted, await submitter.SubmitAsync(default));

		var actions = (await outbox.ReadAsync(default)).Actions;
		Assert.Equal([workout.OperationId, night.OperationId], actions.Select(action => action.OperationId));
		Assert.Equal([OfflineActionKind.LogSession, OfflineActionKind.LogSleep], actions.Select(action => action.Kind));
		Assert.True(await store.ReadAsync(default) is { Workout: null, Night: null });
	}

	/// <summary>
	/// When the app stopped after queueing and before forgetting, the next start queues nothing twice.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SubmitAsync_AfterCrash_QueuesOnce()
	{
		var workout = FinishedWorkout();
		await store.UpdateAsync(state => state with { Workout = workout }, default);
		await submitter.SubmitAsync(default);
		await store.UpdateAsync(state => state with { Workout = workout }, default);
		await submitter.SubmitAsync(default);
		Assert.Single((await outbox.ReadAsync(default)).Actions);
		Assert.Null((await store.ReadAsync(default)).Workout);
	}

	/// <summary>
	/// A refused workout opens again, and a refused night keeps its end, so that neither disappears.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SubmitAsync_QueueFull_KeepsDraft()
	{
		for (var index = 0; index < OfflinePolicy.Capacity; index++)
		{
			await store.UpdateAsync(state => state with { Workout = FinishedWorkout() }, default);
			await submitter.SubmitAsync(default);
		}

		await store.UpdateAsync(state => state with { Workout = FinishedWorkout(), Night = FinishedNight() }, default);
		Assert.Equal(EnqueueOutcome.Full, await submitter.SubmitAsync(default));
		Assert.True(await store.ReadAsync(default) is { Workout.Finished: null, Night.Finished: not null });
	}

	/// <summary>
	/// What is not finished stays on the phone.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SubmitAsync_Unfinished_SendsNothing()
	{
		await store.UpdateAsync(state => state with { Night = Night(), Workout = FinishedWorkout() with { Finished = null } }, default);
		Assert.Equal(EnqueueOutcome.Accepted, await submitter.SubmitAsync(default));
		Assert.Empty((await outbox.ReadAsync(default)).Actions);
		Assert.True(await store.ReadAsync(default) is { Workout: not null, Night: not null });
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		store.Dispose();
		outbox.Dispose();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a night that began.
	/// </summary>
	/// <returns>The night.</returns>
	private static StartedNight Night() => new(Guid.NewGuid(), Now, Now.AddHours(12));

	/// <summary>
	/// Builds a night that ended.
	/// </summary>
	/// <returns>The night.</returns>
	private static StartedNight FinishedNight()
	{
		var night = Night();
		return night with { Finished = new LogSleepRequest(Now, Now.AddHours(8), SleepSource.Manual, null, null, night.OperationId, Now.AddHours(8)) };
	}

	/// <summary>
	/// Builds a workout that ended.
	/// </summary>
	/// <returns>The workout.</returns>
	private static WorkoutDraft FinishedWorkout()
	{
		var id = Guid.NewGuid();
		return new WorkoutDraft(id, Now, [])
		{
			Finished = new LogSessionRequest(ActivityKind.Strength, 45, Now, MeasurementSource.Manual, null, null, id, Now, [new DoneExercise("squat", null, ExerciseMeasure.WeightAndReps, [new ExerciseSet(10, 40)])]),
		};
	}
	#endregion
}
