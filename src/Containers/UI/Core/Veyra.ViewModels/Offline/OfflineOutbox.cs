namespace Veyra.ViewModels.Offline;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the offline actions of the signed-in account in one encrypted file and replays them in order.
/// </summary>
/// <param name="file">The action file, kept apart from the read cache.</param>
/// <param name="api">Sends the actions.</param>
/// <param name="sessions">Says whose actions may be recorded and sent.</param>
/// <param name="clock">Stamps and expires actions.</param>
/// <param name="logger">Records the type of a failure to update the file.</param>
public sealed partial class OfflineOutbox(IProtectedFile file, IApiClient api, ISessionManager sessions, TimeProvider clock, ILogger<OfflineOutbox> logger)
	: IOfflineOutbox, ISessionBoundData, IDisposable
{
	#region Constants
	/// <summary>
	/// Raised when the layout of the queue file changes, so an older file is not misread.
	/// </summary>
	private const int FileVersion = 1;
	#endregion

	#region Fields
	/// <summary>
	/// Guards the file.
	/// </summary>
	private readonly SemaphoreSlim fileGate = new(1, 1);

	/// <summary>
	/// Lets one replay run at a time, so an action is never sent twice in parallel.
	/// </summary>
	private readonly SemaphoreSlim replayGate = new(1, 1);

	/// <summary>
	/// Reads and writes the file that holds the queue together with the account it belongs to.
	/// </summary>
	private readonly JsonFile<OfflineQueueFile> store = new(file);

	/// <summary>
	/// Counts the clears, so that a write that started before one is dropped.
	/// </summary>
	private int generation;
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region IOfflineOutbox Implementation
	/// <inheritdoc />
	public async Task<EnqueueOutcome> EnqueueAsync<T>(OfflineActionKind kind, string label, Func<Guid, DateTimeOffset, ApiRequest<T>> build, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(build);
		var now = clock.GetUtcNow();
		var operationId = Guid.CreateVersion7();
		return await EnqueueAsync(kind, label, operationId, now, build(operationId, now), cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<EnqueueOutcome> EnqueueAsync<T>(
		OfflineActionKind kind,
		string label,
		Guid operationId,
		DateTimeOffset recordedAtUtc,
		ApiRequest<T> request,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		if (sessions.State != SessionState.SignedIn)
		{
			return EnqueueOutcome.NotSignedIn;
		}

		var owner = (Account: sessions.AccountId, Generation: Volatile.Read(ref generation));
		var body = JsonSerializer.SerializeToElement(request.Body, request.Body?.GetType() ?? typeof(object), ApiJson.Options);
		var action = new OfflineAction(operationId, kind, recordedAtUtc, request.Method.Method, request.Path, body, label, OfflineActionState.Pending, null, 0, null);
		return await AppendAsync(action, owner, cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<QueueSnapshot> ReadAsync(CancellationToken cancellationToken)
	{
		var actions = await UpdateAsync(current => current, cancellationToken).ConfigureAwait(false);
		var now = clock.GetUtcNow();
		var pending = actions.Count(action => action.State == OfflineActionState.Pending);
		var attention = actions.Count(action => action.State == OfflineActionState.NeedsAttention);
		var expiring = actions.Count(action => OfflinePolicy.IsExpiringSoon(action, now));
		return new QueueSnapshot(actions, pending, attention, expiring, pending + attention >= OfflinePolicy.WarningCount, store.WasDamaged);
	}

	/// <inheritdoc />
	public Task<int> ReplayAsync(CancellationToken cancellationToken) => SendQueuedAsync(isWaitIgnored: false, cancellationToken);

	/// <inheritdoc />
	public Task<int> ReplayNowAsync(CancellationToken cancellationToken) => SendQueuedAsync(isWaitIgnored: true, cancellationToken);

	/// <inheritdoc />
	public Task RetryAsync(Guid operationId, CancellationToken cancellationToken) =>
		ChangeAsync(operationId, action => action with { State = OfflineActionState.Pending, Code = null, Attempts = 0, NextAttemptAtUtc = null }, cancellationToken);

	/// <inheritdoc />
	public Task DiscardAsync(Guid operationId, CancellationToken cancellationToken) =>
		UpdateAsync(actions => actions.Where(action => action.OperationId != operationId).ToList(), cancellationToken);
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		Interlocked.Increment(ref generation);
		await fileGate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			fileGate.Release();
		}

		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		fileGate.Dispose();
		replayGate.Dispose();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Logs that the queue file could not be updated. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The waiting actions could not be updated: {Kind}")]
	private static partial void LogNotUpdated(ILogger logger, string kind);

	/// <summary>
	/// An ended session, passing failures and two changes that met keep the order: nothing later is sent first.
	/// </summary>
	/// <param name="error">Why the server call failed.</param>
	/// <returns>Whether the rest of the queue must wait: the server cannot be reached, another change came first or the session is refused.</returns>
	private static bool StopsReplay(ApiError error) => error.IsTransient || error.IsConcurrencyConflict || error.Status == 401;

	/// <summary>
	/// Adds a change to the stored queue when there is room.
	/// </summary>
	/// <param name="action">The change to send later.</param>
	/// <param name="owner">The account and the clear count when the person acted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the change was stored, or why not.</returns>
	private async Task<EnqueueOutcome> AppendAsync(OfflineAction action, (Guid? Account, int Generation) owner, CancellationToken cancellationToken)
	{
		var unsent = 0;
		var isAbandoned = false;
		try
		{
			var actions = await UpdateAsync(
				current =>
				{
					if (owner != (sessions.AccountId, Volatile.Read(ref generation)))
					{
						isAbandoned = true;
						return current;
					}

					// Stored before, when the app stopped between storing it here and forgetting the draft.
					if (current.Any(item => item.OperationId == action.OperationId))
					{
						return current;
					}

					var kept = current.Where(item => item.State != OfflineActionState.Synced).ToList();
					unsent = kept.Count;
					if (unsent < OfflinePolicy.Capacity)
					{
						kept.Add(action);
					}

					return kept;
				},
				cancellationToken).ConfigureAwait(false);
			if (isAbandoned || actions.Count == 0)
			{
				return EnqueueOutcome.NotSignedIn;
			}

			if (unsent >= OfflinePolicy.Capacity)
			{
				return EnqueueOutcome.Full;
			}

			return actions.Count >= OfflinePolicy.WarningCount ? EnqueueOutcome.AcceptedNearCapacity : EnqueueOutcome.Accepted;
		}
		catch (IOException)
		{
			return EnqueueOutcome.NotStored;
		}
	}

	/// <summary>
	/// Finds the oldest change that may be sent now.
	/// </summary>
	/// <param name="isWaitIgnored">Whether the person asked to send, which ignores the waiting time after a failure.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The oldest change that is due and the account it belongs to, or <see langword="null"/> when none is.</returns>
	private async Task<(OfflineAction Action, Guid AccountId)?> NextAsync(bool isWaitIgnored, CancellationToken cancellationToken)
	{
		var actions = await UpdateAsync(current => current, cancellationToken).ConfigureAwait(false);
		var head = actions.FirstOrDefault(action => action.State == OfflineActionState.Pending);
		if (head is null || sessions.State != SessionState.SignedIn || sessions.AccountId is not { } account)
		{
			return null;
		}

		return !isWaitIgnored && head.NextAttemptAtUtc > clock.GetUtcNow() ? null : (head, account);
	}

	/// <summary>
	/// Sends the waiting actions in order until one has to wait.
	/// </summary>
	/// <param name="isWaitIgnored">Whether the person asked to send, which ignores the waiting time after a failure.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>How many actions the server accepted; zero when the queue file could not be updated.</returns>
	private async Task<int> SendQueuedAsync(bool isWaitIgnored, CancellationToken cancellationToken)
	{
		await replayGate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var accepted = 0;
			while (await NextAsync(isWaitIgnored, cancellationToken).ConfigureAwait(false) is { } next)
			{
				var error = await SendAsync(next.Action, next.AccountId, cancellationToken).ConfigureAwait(false);
				if (error is not null && StopsReplay(error))
				{
					await PostponeAsync(next.Action, error, cancellationToken).ConfigureAwait(false);
					break;
				}

				accepted += error is null ? 1 : 0;
				await SettleAsync(next.Action.OperationId, error, cancellationToken).ConfigureAwait(false);
			}

			return accepted;
		}
		catch (IOException exception)
		{
			// The file could not be updated; the actions stay and the server ignores a repeated one.
			LogNotUpdated(logger, exception.GetType().Name);
			return 0;
		}
		finally
		{
			replayGate.Release();
		}
	}

	/// <summary>
	/// Sends one queued change for the account that made it.
	/// </summary>
	/// <param name="action">The stored change.</param>
	/// <param name="account">The account it belongs to; it is not sent under another one.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="null"/> when the server accepted the change, otherwise its error.</returns>
	private async Task<ApiError?> SendAsync(OfflineAction action, Guid account, CancellationToken cancellationToken)
	{
		var request = new ApiRequest<JsonElement>(new HttpMethod(action.Method), action.Path, action.Body) { AccountId = account };
		var result = await api.SendAsync(request, cancellationToken).ConfigureAwait(false);
		return result.Error;
	}

	/// <summary>
	/// Delays the next attempt of a change after a passing failure.
	/// </summary>
	/// <param name="action">The change that could not be sent.</param>
	/// <param name="error">Why it could not be sent.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the later attempt time is stored.</returns>
	private Task PostponeAsync(OfflineAction action, ApiError error, CancellationToken cancellationToken)
	{
		// A refused session says nothing about the action, so it does not count as an attempt.
		if (error.Status == 401)
		{
			return Task.CompletedTask;
		}

		var attempts = action.Attempts + 1;
		var next = clock.GetUtcNow() + OfflinePolicy.DelayAfter(attempts);
		return ChangeAsync(action.OperationId, current => current with { Attempts = attempts, NextAttemptAtUtc = next }, cancellationToken);
	}

	/// <summary>
	/// Records the answer of the server for a change.
	/// </summary>
	/// <param name="operationId">The identifier that makes a repeat of the change harmless.</param>
	/// <param name="error">The refusal, or <see langword="null"/> when it was accepted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The queue after the change was marked as synced or refused.</returns>
	private Task<IReadOnlyList<OfflineAction>> SettleAsync(Guid operationId, ApiError? error, CancellationToken cancellationToken) =>
		ChangeAsync(
			operationId,
			action => action with
			{
				State = error is null ? OfflineActionState.Synced : OfflineActionState.NeedsAttention,
				Code = error?.Code,
				NextAttemptAtUtc = null,
			},
			cancellationToken);

	/// <summary>
	/// Edits one queued change and stores the queue.
	/// </summary>
	/// <param name="operationId">The identifier of the change to edit.</param>
	/// <param name="change">Returns the change as it must be from now on.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The queue with that one change replaced.</returns>
	private Task<IReadOnlyList<OfflineAction>> ChangeAsync(Guid operationId, Func<OfflineAction, OfflineAction> change, CancellationToken cancellationToken) =>
		UpdateAsync(actions => actions.Select(action => action.OperationId == operationId ? change(action) : action).ToList(), cancellationToken);

	/// <summary>
	/// Applies a change to the signed-in account's actions under the file lock and expires old ones.
	/// </summary>
	/// <param name="change">Returns the queue as it must be from now on.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The queue as it is stored after the edit.</returns>
	private async Task<IReadOnlyList<OfflineAction>> UpdateAsync(
		Func<IReadOnlyList<OfflineAction>, IReadOnlyList<OfflineAction>> change,
		CancellationToken cancellationToken)
	{
		IReadOnlyList<OfflineAction> result;
		bool isChanged;
		await fileGate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (sessions.AccountId is not { } account)
			{
				return [];
			}

			var stored = await store.ReadAsync(cancellationToken).ConfigureAwait(false);
			if (stored is not null && stored.AccountId != account)
			{
				await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
				stored = null;
			}

			var before = stored?.Actions ?? [];
			result = DropSuperseded(change(Expire(before)));
			isChanged = !before.SequenceEqual(result);
			if (isChanged)
			{
				await store.WriteAsync(new OfflineQueueFile(FileVersion, account, result), cancellationToken).ConfigureAwait(false);
			}
		}
		finally
		{
			fileGate.Release();
		}

		if (isChanged)
		{
			Changed?.Invoke(this, EventArgs.Empty);
		}

		return result;
	}

	/// <summary>
	/// A check-off sets the state of one item, so a later one for the same item makes an unsent earlier one obsolete: sending it
	/// again would overwrite the newer state.
	/// </summary>
	/// <param name="actions">The actions in the order they were recorded.</param>
	/// <returns>The actions without the obsolete ones that need attention.</returns>
	private static List<OfflineAction> DropSuperseded(IReadOnlyList<OfflineAction> actions) => actions
		.Where((action, index) => action.State != OfflineActionState.NeedsAttention
			|| action.Kind is not (OfflineActionKind.RoutineCheckOff or OfflineActionKind.ShoppingCheckOff)
			|| !actions.Skip(index + 1).Any(later => string.Equals(later.Path, action.Path, StringComparison.Ordinal)))
		.ToList();

	/// <summary>
	/// Marks the changes that are too old to send as expired.
	/// </summary>
	/// <param name="actions">The queue as it was read.</param>
	/// <returns>The changes still worth keeping, with those that are too old marked as expired.</returns>
	private List<OfflineAction> Expire(IReadOnlyList<OfflineAction> actions)
	{
		var now = clock.GetUtcNow();
		return actions
			.Select(action => action.State == OfflineActionState.Pending && OfflinePolicy.IsExpired(action, now)
				? action with { State = OfflineActionState.NeedsAttention, Code = OfflinePolicy.ExpiredCode, NextAttemptAtUtc = null }
				: action)
			.ToList();
	}
	#endregion
}
