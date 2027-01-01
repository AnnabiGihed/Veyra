namespace Veyra.ViewModels.Reminders;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fetches the reminders, reconciles them with the notifications and applies the changes. The intended state is
///               stored before Android is called, so a stop at any point is repaired by the next run.
/// </summary>
/// <param name="file">The reminder state file.</param>
/// <param name="api">Reads the reminders.</param>
/// <param name="scheduler">Schedules with Android.</param>
/// <param name="sessions">Says whether an account is signed in.</param>
/// <param name="localizer">Words the notifications.</param>
/// <param name="clock">Tells the time.</param>
/// <param name="reset">Cancels every reminder of the phone without the stored list, where the host can.</param>
/// <param name="drafts">Tells whether the person is asleep, which silences reminders.</param>
public sealed class ReminderCoordinator(
	IProtectedFile file,
	IApiClient api,
	IReminderScheduler scheduler,
	ISessionManager sessions,
	ILocalizer localizer,
	TimeProvider clock,
	IReminderReset? reset = null,
	IDraftStore? drafts = null) : IReminderCoordinator, ISessionBoundData, IDisposable
{
	#region Fields
	/// <summary>
	/// Lets one reconciliation run at a time.
	/// </summary>
	private readonly SemaphoreSlim gate = new(1, 1);

	/// <summary>
	/// The reminder state file.
	/// </summary>
	private readonly JsonFile<ReminderState> store = new(file);
	#endregion

	#region IReminderCoordinator Implementation
	/// <inheritdoc />
	public async Task SynchronizeAsync(CancellationToken cancellationToken)
	{
		if (sessions.State != SessionState.SignedIn)
		{
			return;
		}

		var account = sessions.AccountId;
		var fetched = await api.SendAsync(Endpoints.Reminders(), cancellationToken).ConfigureAwait(false);
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			// The account may have left the phone while the server was answering.
			if (sessions.State == SessionState.SignedIn && sessions.AccountId == account)
			{
				await ApplyAsync(fetched.Value?.Reminders, isRestore: false, cancellationToken).ConfigureAwait(false);
			}
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task RestoreAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await ApplyAsync(null, isRestore: true, cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			// First and without the stored list: reminders of an account that leaves may never fire, also when the list is
			// unreadable.
			if (reset is not null)
			{
				await reset.CancelAllAsync(cancellationToken).ConfigureAwait(false);
			}

			var state = await store.ReadAsync(cancellationToken).ConfigureAwait(false);
			await CancelEachAsync(state?.Registry?.Reminders ?? [], cancellationToken).ConfigureAwait(false);
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => gate.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the state; reminders of another account are cancelled and dropped.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The state to work from.</returns>
	private async Task<ReminderState> LoadAsync(CancellationToken cancellationToken)
	{
		var state = await store.ReadAsync(cancellationToken).ConfigureAwait(false);
		if (state?.Registry?.Reminders is null)
		{
			return ReminderState.Empty with { AccountId = sessions.AccountId };
		}

		if (sessions.AccountId is { } account && state.AccountId != account)
		{
			await CancelEachAsync(state.Registry.Reminders, cancellationToken).ConfigureAwait(false);
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
			return ReminderState.Empty with { AccountId = account };
		}

		return state;
	}

	/// <summary>
	/// Stores the intention, calls Android and stores the outcome.
	/// </summary>
	/// <param name="fetched">The reminders from the server, or null to keep the stored ones.</param>
	/// <param name="isRestore">Whether everything is scheduled again.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is stored.</returns>
	private async Task ApplyAsync(IReadOnlyList<ScheduledReminder>? fetched, bool isRestore, CancellationToken cancellationToken)
	{
		var state = await LoadAsync(cancellationToken).ConfigureAwait(false);
		var reminders = fetched ?? state.Reminders;

		// Only what sounds is left out. The stored list stays complete, so waking up brings the others back without a connection.
		var night = drafts is null ? null : (await drafts.ReadAsync(cancellationToken).ConfigureAwait(false)).Night;
		var audible = night is null ? reminders : reminders.Where(night.Allows).ToList();
		var plan = ReminderReconciler.Reconcile(audible, state.Registry, clock.GetUtcNow(), isRestore, localizer.Culture.Name);
		var scheduling = plan.Operations.Where(operation => operation.Details is not null).Select(operation => operation.Entry.Id).ToHashSet();
		var leaving = plan.Operations.Where(operation => operation.Details is null).Select(operation => operation.Entry with { IsCancelling = true });
		var intended = plan.Registry.Reminders.Select(entry => scheduling.Contains(entry.Id) ? entry with { IsAccepted = false } : entry).ToList();
		var next = state with { Reminders = reminders, Registry = plan.Registry with { Reminders = [.. intended, .. leaving] } };
		await store.WriteAsync(next, cancellationToken).ConfigureAwait(false);

		var accepted = new HashSet<Guid>();
		foreach (var operation in plan.Operations)
		{
			if (await PerformAsync(operation, cancellationToken).ConfigureAwait(false))
			{
				accepted.Add(operation.Entry.Id);
			}
		}

		var settled = intended.Select(entry => accepted.Contains(entry.Id) ? entry with { IsAccepted = true } : entry).ToList();
		await store.WriteAsync(next with { Registry = plan.Registry with { Reminders = settled } }, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Makes one change. A refused reminder leaves no older notification behind and is tried again next time.
	/// </summary>
	/// <param name="operation">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether a reminder was accepted.</returns>
	private async Task<bool> PerformAsync(ReminderOperation operation, CancellationToken cancellationToken)
	{
		var entry = operation.Entry;
		if (operation.Details is { } reminder)
		{
			var body = string.Join(", ", reminder.Items.Select(item => item.Name ?? localizer[$"Reminder.{item.Code}"]));
			var registration = new ReminderRegistration(
				entry.RequestCode, entry.Id, reminder.Category, entry.AtUtc, localizer.Name(reminder.Category), body);
			if (await scheduler.ScheduleAsync(registration, cancellationToken).ConfigureAwait(false))
			{
				return true;
			}
		}

		await scheduler.CancelAsync(entry.RequestCode, entry.Id, cancellationToken).ConfigureAwait(false);
		return false;
	}

	/// <summary>
	/// Cancels every reminder even when one of them fails, and then fails so that the record is kept for another try.
	/// </summary>
	/// <param name="entries">The reminders.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when all are cancelled.</returns>
	/// <exception cref="AggregateException">At least one reminder could not be cancelled.</exception>
	private async Task CancelEachAsync(IReadOnlyList<RegisteredReminder> entries, CancellationToken cancellationToken)
	{
		var failures = new List<Exception>();
		foreach (var entry in entries)
		{
			try
			{
				await scheduler.CancelAsync(entry.RequestCode, entry.Id, cancellationToken).ConfigureAwait(false);
			}
			catch (Exception exception) when (exception is not OperationCanceledException)
			{
				failures.Add(exception);
			}
		}

		if (failures.Count > 0)
		{
			throw new AggregateException("Some reminders could not be cancelled.", failures);
		}
	}
	#endregion
}
