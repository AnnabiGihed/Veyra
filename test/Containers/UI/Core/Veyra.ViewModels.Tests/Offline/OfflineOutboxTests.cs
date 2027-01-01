namespace Veyra.ViewModels.Tests.Offline;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the rules of the offline action file.
/// </summary>
public sealed class OfflineOutboxTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The file.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The api.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The sessions.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The clock.
	/// </summary>
	private readonly FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 29, 8, 0, 0, TimeSpan.Zero));

	/// <summary>
	/// The queue under test, on a fake clock and transport.
	/// </summary>
	private readonly OfflineOutbox outbox;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="OfflineOutboxTests"/> class.
	/// </summary>
	public OfflineOutboxTests() => outbox = new OfflineOutbox(file, api, sessions, clock, NullLogger<OfflineOutbox>.Instance);
	#endregion

	#region Recording Tests
	/// <summary>
	/// Verifies that a recorded action waits with the identifier it will be sent with.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task EnqueueAsync_SignedIn_StoresPendingWithStableOperationId()
	{
		var outcome = await AddWaterAsync();
		var action = Assert.Single((await outbox.ReadAsync(default)).Actions);
		Assert.Equal(EnqueueOutcome.Accepted, outcome);
		Assert.Equal(OfflineActionState.Pending, action.State);
		Assert.Equal(action.OperationId, action.Body.GetProperty("operationId").GetGuid());
	}

	/// <summary>
	/// Verifies that the demo and an ended session record nothing.
	/// </summary>
	/// <param name="state">The session state that must refuse.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(SessionState.Demo)]
	[InlineData(SessionState.Ended)]
	[InlineData(SessionState.SignedOut)]
	public async Task EnqueueAsync_NotSignedIn_Refuses(SessionState state)
	{
		sessions.State = state;
		Assert.Equal(EnqueueOutcome.NotSignedIn, await AddWaterAsync());
		Assert.Null(file.Content);
	}

	/// <summary>
	/// Verifies the warning at 180 and the refusal after 200 unsent actions.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task EnqueueAsync_AtLimits_WarnsThenRefuses()
	{
		var outcomes = new List<EnqueueOutcome>();
		for (var index = 0; index <= OfflinePolicy.Capacity; index++)
		{
			outcomes.Add(await AddWaterAsync());
		}

		Assert.Equal(EnqueueOutcome.Accepted, outcomes[OfflinePolicy.WarningCount - 2]);
		Assert.Equal(EnqueueOutcome.AcceptedNearCapacity, outcomes[OfflinePolicy.WarningCount - 1]);
		Assert.Equal(EnqueueOutcome.AcceptedNearCapacity, outcomes[OfflinePolicy.Capacity - 1]);
		Assert.Equal(EnqueueOutcome.Full, outcomes[OfflinePolicy.Capacity]);
		Assert.Equal(OfflinePolicy.Capacity, (await outbox.ReadAsync(default)).PendingCount);
	}

	/// <summary>
	/// Verifies that a phone without room says so.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task EnqueueAsync_WriteFails_ReportsNotStored()
	{
		file.IsFull = true;
		Assert.Equal(EnqueueOutcome.NotStored, await AddWaterAsync());
	}

	/// <summary>
	/// Verifies that while the protection of the phone fails, waiting actions are neither lost, sent nor overwritten.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Outbox_ProtectorFailsWithWaitingActions_KeepsThem()
	{
		await AddWaterAsync();
		var stored = file.Content;
		file.IsUnavailable = true;
		Assert.Equal(EnqueueOutcome.NotStored, await AddWaterAsync());
		Assert.Equal(0, await outbox.ReplayAsync(default));
		Assert.Empty(api.Calls);
		Assert.Equal(stored, file.Content);
		file.IsUnavailable = false;
		Assert.Single((await outbox.ReadAsync(default)).Actions);
	}

	/// <summary>
	/// Verifies that an unreadable file is removed and reported.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_DamagedFile_RemovesAndReports()
	{
		file.IsDamaged = true;
		var snapshot = await outbox.ReadAsync(default);
		Assert.True(snapshot.WasDamaged);
		Assert.Empty(snapshot.Actions);
	}
	#endregion

	#region Replay Tests
	/// <summary>
	/// Verifies that actions are sent in the order they were recorded.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_Success_SendsInOrderAndMarksSynced()
	{
		await AddWaterAsync();
		await CheckRoutineAsync();
		Assert.Equal(2, await outbox.ReplayAsync(default));
		Assert.Equal("POST hydration/entries", api.Calls[0]);
		Assert.StartsWith("POST schedule/occurrences/", api.Calls[1], StringComparison.Ordinal);
		Assert.All((await outbox.ReadAsync(default)).Actions, action => Assert.Equal(OfflineActionState.Synced, action.State));
	}

	/// <summary>
	/// Verifies that passing failures keep the order, delay the retry and never drop the action.
	/// </summary>
	/// <param name="status">The HTTP status of the passing failure.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(0)]
	[InlineData(408)]
	[InlineData(429)]
	[InlineData(503)]
	public async Task ReplayAsync_TransientFailure_KeepsPendingAndBacksOff(int status)
	{
		await AddWaterAsync();
		await CheckRoutineAsync();
		api.Failures.Enqueue(new ApiError(status, "Passing", "Later."));
		await outbox.ReplayAsync(default);
		await outbox.ReplayAsync(default);
		var head = (await outbox.ReadAsync(default)).Actions[0];
		Assert.Single(api.Calls);
		Assert.Equal(OfflineActionState.Pending, head.State);
		Assert.Equal(1, head.Attempts);
		clock.Advance(OfflinePolicy.DelayAfter(1));
		Assert.Equal(2, await outbox.ReplayAsync(default));
	}

	/// <summary>
	/// Verifies that a manual retry ignores the delay.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_Manual_IgnoresDelay()
	{
		await AddWaterAsync();
		api.Failures.Enqueue(ApiError.Unreachable());
		await outbox.ReplayAsync(default);
		Assert.Equal(1, await outbox.ReplayNowAsync(default));
	}

	/// <summary>
	/// Verifies that the delay doubles and stops growing.
	/// </summary>
	[Fact]
	public void DelayAfter_ManyAttempts_IsBounded()
	{
		Assert.Equal(TimeSpan.FromSeconds(4), OfflinePolicy.DelayAfter(2));
		Assert.Equal(TimeSpan.FromMinutes(15), OfflinePolicy.DelayAfter(100));
	}

	/// <summary>
	/// Verifies that a refusal needs attention, is not retried, and does not block what follows.
	/// </summary>
	/// <param name="status">The HTTP status of the refusal.</param>
	/// <param name="code">The error code the server gives with it.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(403, "Privacy.Feature.Disabled")]
	[InlineData(409, "Schedule.Occurrence.Replaced")]
	[InlineData(404, "Shopping.List.NotFound")]
	public async Task ReplayAsync_Refused_NeedsAttentionWithCode(int status, string code)
	{
		await CheckRoutineAsync();
		await AddWaterAsync();
		api.Failures.Enqueue(new ApiError(status, code, "No."));
		Assert.Equal(1, await outbox.ReplayAsync(default));
		await outbox.ReplayNowAsync(default);
		var snapshot = await outbox.ReadAsync(default);
		Assert.Equal(code, snapshot.Actions[0].Code);
		Assert.Equal(1, snapshot.AttentionCount);
		Assert.Equal(2, api.Calls.Count);
	}

	/// <summary>
	/// Verifies that an ended session stops the replay without counting an attempt.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_Unauthorized_Stops()
	{
		await AddWaterAsync();
		await AddWaterAsync();
		api.Failures.Enqueue(ApiError.SessionEnded());
		await outbox.ReplayAsync(default);
		var snapshot = await outbox.ReadAsync(default);
		Assert.Single(api.Calls);
		Assert.Equal(2, snapshot.PendingCount);
		Assert.Equal(0, snapshot.Actions[0].Attempts);
	}

	/// <summary>
	/// Verifies that actions are never sent for another account and are removed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_OtherAccount_SendsNothing()
	{
		await AddWaterAsync();
		sessions.AccountId = Guid.NewGuid();
		Assert.Equal(0, await outbox.ReplayNowAsync(default));
		Assert.Empty(api.Calls);
		Assert.Null(file.Content);
	}

	/// <summary>
	/// Verifies the warning a day before expiry and the stop at seven days.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_Ageing_WarnsThenExpires()
	{
		await AddWaterAsync();
		clock.Advance(TimeSpan.FromDays(6));
		Assert.Equal(1, (await outbox.ReadAsync(default)).ExpiringSoonCount);
		clock.Advance(TimeSpan.FromDays(1));
		var action = Assert.Single((await outbox.ReadAsync(default)).Actions);
		Assert.Equal(OfflinePolicy.ExpiredCode, action.Code);
		await outbox.RetryAsync(action.OperationId, default);
		Assert.Equal(0, await outbox.ReplayNowAsync(default));
		Assert.Empty(api.Calls);
	}

	/// <summary>
	/// Verifies that a recorded action survives the app being killed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_NewInstance_SendsStoredActionWithSameBody()
	{
		await AddWaterAsync();
		var stored = (await outbox.ReadAsync(default)).Actions[0].Body.GetRawText();
		using var restarted = new OfflineOutbox(file, api, sessions, clock, NullLogger<OfflineOutbox>.Instance);
		Assert.Equal(1, await restarted.ReplayAsync(default));
		Assert.Equal(stored, System.Text.Json.JsonSerializer.Serialize(api.Bodies[0], ApiJson.Options));
	}

	/// <summary>
	/// Verifies that parallel replays send an action once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_InParallel_SendsOnce()
	{
		await AddWaterAsync();
		await Task.WhenAll(outbox.ReplayAsync(default), outbox.ReplayAsync(default));
		Assert.Single(api.Calls);
	}

	/// <summary>
	/// Verifies that giving up removes the action and sign-out removes the file.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task DiscardAndClear_RemoveActions()
	{
		await AddWaterAsync();
		await AddWaterAsync();
		var first = (await outbox.ReadAsync(default)).Actions[0];
		await outbox.DiscardAsync(first.OperationId, default);
		Assert.Single((await outbox.ReadAsync(default)).Actions);
		await outbox.ClearAsync(default);
		Assert.Null(file.Content);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => outbox.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Queues a drink of water.
	/// </summary>
	/// <returns>Whether the drink was stored, or why not.</returns>
	private Task<EnqueueOutcome> AddWaterAsync() => outbox.EnqueueAsync(
		OfflineActionKind.AddWater,
		"250 ml",
		(id, at) => Endpoints.AddWater(new AddWaterRequest(id, at, at, 250, WaterSource.QuickAmount)),
		default);

	/// <summary>
	/// Queues the tick of a routine.
	/// </summary>
	/// <returns>Whether the check was stored, or why not.</returns>
	private Task<EnqueueOutcome> CheckRoutineAsync() => outbox.EnqueueAsync(
		OfflineActionKind.RoutineCheckOff,
		"Shower",
		(id, at) => Endpoints.CompleteOccurrence(Guid.NewGuid(), new CompletionRequest(id, at, true)),
		default);
	#endregion
}
