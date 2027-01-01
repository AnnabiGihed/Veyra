namespace Veyra.ViewModels.Tests.Offline;

using System.Text.Json;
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
/// Purpose     : Verifies lost answers, conflicts, superseded check-offs, disabled features, replaced lists and unreadable
///               answers.
/// </summary>
public sealed class OfflineConflictTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The protected file in memory.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The fake server.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The session under test or its stand-in.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The controllable time.
	/// </summary>
	private readonly FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 29, 8, 0, 0, TimeSpan.Zero));

	/// <summary>
	/// The queue under test.
	/// </summary>
	private readonly OfflineOutbox outbox;

	/// <summary>
	/// The checked item.
	/// </summary>
	private readonly Guid item = Guid.NewGuid();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="OfflineConflictTests"/> class.
	/// </summary>
	public OfflineConflictTests() => outbox = new OfflineOutbox(file, api, sessions, clock, NullLogger<OfflineOutbox>.Instance);
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that after a lost success answer the identical operation is sent again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_LostAnswer_SendsTheSameOperation()
	{
		await CheckAsync(true);
		api.Failures.Enqueue(ApiError.Unreachable());

		await outbox.ReplayAsync(default);
		await outbox.ReplayNowAsync(default);

		Assert.Equal(api.Calls[0], api.Calls[1]);
		Assert.Equal(((JsonElement)api.Bodies[0]!).GetRawText(), ((JsonElement)api.Bodies[1]!).GetRawText());
		Assert.Equal(OfflineActionState.Synced, Assert.Single(await ActionsAsync()).State);
	}

	/// <summary>
	/// Verifies that a concurrency conflict is tried again instead of asking the person.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_ConcurrencyConflict_StaysPending()
	{
		await CheckAsync(true);
		api.Failures.Enqueue(new ApiError(409, ApiError.ConcurrencyCode, "Changed."));

		await outbox.ReplayAsync(default);

		Assert.Equal(OfflineActionState.Pending, Assert.Single(await ActionsAsync()).State);
	}

	/// <summary>
	/// Verifies that a disabled feature and a replaced list need attention and do not block later actions.
	/// </summary>
	/// <param name="status">The HTTP status of the refusal.</param>
	/// <param name="code">The error code of the refusal.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(403, ApiError.FeatureDisabledCode)]
	[InlineData(409, "Shopping.List.Replaced")]
	public async Task ReplayAsync_Refused_NeedsAttention(int status, string code)
	{
		await CheckAsync(true);
		api.Failures.Enqueue(new ApiError(status, code, "No."));

		await outbox.ReplayAsync(default);

		var action = Assert.Single(await ActionsAsync());
		Assert.Equal((OfflineActionState.NeedsAttention, code), (action.State, action.Code));
	}

	/// <summary>
	/// Verifies that a later check-off of the same item removes the failed earlier one, so it can never be retried over it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RetryAsync_NewerCheckOffOfSameItem_DoesNotSendTheOlder()
	{
		await CheckAsync(true);
		api.Failures.Enqueue(new ApiError(409, "Shopping.List.Closed", "No."));
		await outbox.ReplayAsync(default);
		var older = Assert.Single(await ActionsAsync()).OperationId;
		await CheckAsync(false);
		await outbox.ReplayAsync(default);

		await outbox.RetryAsync(older, default);
		await outbox.ReplayNowAsync(default);

		Assert.Equal(2, api.Calls.Count);
		Assert.DoesNotContain(await ActionsAsync(), action => action.OperationId == older);
	}

	/// <summary>
	/// Verifies that an accepted action with an unreadable answer is not sent forever.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReplayAsync_UnreadableAnswer_IsNotSentAgain()
	{
		await CheckAsync(true);
		api.Failures.Enqueue(ApiError.Unreadable(200));

		await outbox.ReplayAsync(default);
		await outbox.ReplayAsync(default);

		Assert.Single(api.Calls);
		Assert.Equal(ApiError.UnreadableCode, Assert.Single(await ActionsAsync()).Code);
	}

	/// <summary>
	/// Verifies that an action recorded before a clear is not written after it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task EnqueueAsync_ClearedMeanwhile_WritesNothing()
	{
		var release = new TaskCompletionSource();
		file.HoldRead = release.Task;
		var reading = outbox.ReadAsync(default);
		var recording = CheckAsync(true);
		var clearing = outbox.ClearAsync(default);

		release.SetResult();
		await Task.WhenAll(reading, recording, clearing);

		Assert.Null(file.Content);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => outbox.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Queues a check-off of the item.
	/// </summary>
	/// <param name="isChecked">The new state.</param>
	/// <returns>Whether it was recorded.</returns>
	private Task<EnqueueOutcome> CheckAsync(bool isChecked) => outbox.EnqueueAsync(
		OfflineActionKind.ShoppingCheckOff,
		"Milk",
		(id, at) => Endpoints.CheckListLine(Guid.Empty, item, new CheckShoppingLineRequest(isChecked, null, id, at, isChecked ? 1 : null, null, null, null)),
		default);

	/// <summary>
	/// Reads the queued actions.
	/// </summary>
	/// <returns>The queue as stored.</returns>
	private async Task<IReadOnlyList<OfflineAction>> ActionsAsync() => (await outbox.ReadAsync(default).ConfigureAwait(false)).Actions;
	#endregion
}
