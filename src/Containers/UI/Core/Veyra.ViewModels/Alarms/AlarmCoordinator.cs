namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fetches the schedule, reconciles it with the registrations and applies the changes. The intended state is
///               stored before Android is called, so a stop at any point is repaired by the next run.
/// </summary>
/// <param name="file">The alarm state file.</param>
/// <param name="api">Reads the schedule.</param>
/// <param name="scheduler">Registers with Android.</param>
/// <param name="permissions">Reads what Android allows.</param>
/// <param name="sessions">Says whether an account is signed in.</param>
/// <param name="localizer">Words the notifications.</param>
/// <param name="clock">Tells the time.</param>
/// <param name="backlog">Holds what happened to alarms and is not recorded yet; only the phone has one.</param>
public sealed class AlarmCoordinator(
	IProtectedFile file,
	IApiClient api,
	IAlarmScheduler scheduler,
	IDevicePermissions permissions,
	ISessionManager sessions,
	ILocalizer localizer,
	TimeProvider clock,
	IAlarmDeliveryBacklog? backlog = null) : IAlarmCoordinator, IAlarmDeliveryLog, ISessionBoundData, IDisposable
{
	#region Static Instances
	/// <summary>
	/// How long a missed alarm stays on the screen.
	/// </summary>
	private static readonly TimeSpan MissedShownFor = TimeSpan.FromDays(2);
	#endregion

	#region Fields
	/// <summary>
	/// Lets one change of the alarm state run at a time; never held while the server is called, so the receiver is not kept
	/// waiting.
	/// </summary>
	private readonly SemaphoreSlim gate = new(1, 1);

	/// <summary>
	/// The alarm state file.
	/// </summary>
	private readonly JsonFile<AlarmState> store = new(file);
	#endregion

	#region Properties
	/// <inheritdoc />
	public AlarmReport? Latest { get; private set; }
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? LatestChanged;
	#endregion

	#region IAlarmCoordinator Implementation
	/// <inheritdoc />
	public async Task<AlarmReport?> SynchronizeAsync(CancellationToken cancellationToken)
	{
		if (sessions.State != SessionState.SignedIn)
		{
			Publish(null);
			return null;
		}

		var account = sessions.AccountId;
		var fetched = await api.SendAsync(Endpoints.Alarms(), cancellationToken).ConfigureAwait(false);
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			// The account may have left the phone while the server was answering.
			if (sessions.State != SessionState.SignedIn || sessions.AccountId != account)
			{
				return null;
			}

			var loaded = await LoadAsync(cancellationToken).ConfigureAwait(false);
			var state = Merge(await DrainAsync(loaded, cancellationToken).ConfigureAwait(false), fetched);
			var report = await ApplyAsync(state, isRestore: false, cancellationToken).ConfigureAwait(false);
			return Publish(fetched.Error is { IsUnreadable: true }
				? report with { Warnings = [.. report.Warnings, AlarmWarning.UpdateRequired] }
				: report);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task<AlarmReport> RestoreAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var loaded = await LoadAsync(cancellationToken).ConfigureAwait(false);
			var state = await DrainAsync(loaded, cancellationToken).ConfigureAwait(false);
			var report = await ApplyAsync(state, isRestore: true, cancellationToken).ConfigureAwait(false);
			Publish(sessions.State == SessionState.SignedIn ? report : null);
			return report;
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region IAlarmDeliveryLog Implementation
	/// <inheritdoc />
	public async Task ApplyWaitingAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var (state, _) = await store.LoadAsync(cancellationToken).ConfigureAwait(false);
			await DrainAsync(state?.Registry?.Alarms is null ? AlarmState.Empty : state, cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var (state, isDamaged) = await store.LoadAsync(cancellationToken).ConfigureAwait(false);
			if (isDamaged)
			{
				await scheduler.CancelRangeAsync(1, AlarmReconciler.MaximumRequestCode, cancellationToken).ConfigureAwait(false);
			}

			await CancelEachAsync(state?.Registry?.Alarms ?? [], cancellationToken).ConfigureAwait(false);
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
			Publish(null);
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
	/// Keeps a report as the newest and tells the open screen. A reconciliation calls it under the gate, so an older report
	/// never replaces a newer one.
	/// </summary>
	/// <param name="report">The report, or null when there is none any more.</param>
	/// <returns>The same report.</returns>
	private AlarmReport? Publish(AlarmReport? report)
	{
		if (report is not null || Latest is not null)
		{
			Latest = report;
			LatestChanged?.Invoke(this, EventArgs.Empty);
		}

		return report;
	}

	/// <summary>
	/// Takes over what the server said; a failure that says nothing about the schedule keeps the stored one.
	/// </summary>
	/// <param name="state">The stored state.</param>
	/// <param name="result">The answer.</param>
	/// <returns>The state to apply.</returns>
	private AlarmState Merge(AlarmState state, ApiResult<AlarmSchedule> result)
	{
		var known = state with { AccountId = sessions.AccountId };
		if (result.Value is { } schedule)
		{
			var isOlder = schedule.Revision > 0 && known.Snapshot is not null && schedule.Revision < known.Snapshot.Revision;
			return isOlder ? known : known with { Snapshot = schedule, FetchedAtUtc = clock.GetUtcNow(), IsEnabled = true, IsRestoreRequired = false };
		}

		if (result.Error is { IsFeatureOff: true })
		{
			return known with { Snapshot = null, FetchedAtUtc = null, IsEnabled = false, IsRestoreRequired = false };
		}

		return result.Error is { IsNotFound: true }
			? known with { Snapshot = null, FetchedAtUtc = clock.GetUtcNow(), IsEnabled = true, IsRestoreRequired = false }
			: known;
	}

	/// <summary>
	/// Reads the state. A damaged file or one of another account never counts as "no alarms": what may be registered is
	/// cancelled first.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The state to work from.</returns>
	private async Task<AlarmState> LoadAsync(CancellationToken cancellationToken)
	{
		var (state, isDamaged) = await store.LoadAsync(cancellationToken).ConfigureAwait(false);
		if (isDamaged || (state is not null && state.Registry?.Alarms is null))
		{
			await scheduler.CancelRangeAsync(1, AlarmReconciler.MaximumRequestCode, cancellationToken).ConfigureAwait(false);
			var rebuilt = AlarmState.Empty with { AccountId = sessions.AccountId, IsRestoreRequired = true };
			await store.WriteAsync(rebuilt, cancellationToken).ConfigureAwait(false);
			return rebuilt;
		}

		if (state is null)
		{
			return AlarmState.Empty;
		}

		if (sessions.AccountId is { } account && state.AccountId != account)
		{
			await CancelEachAsync(state.Registry.Alarms, cancellationToken).ConfigureAwait(false);
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
			return AlarmState.Empty;
		}

		return state;
	}

	/// <summary>
	/// Stores the intention, calls Android, stores the outcome and tells about missed alarms.
	/// </summary>
	/// <param name="state">The state to apply.</param>
	/// <param name="isRestore">Whether the phone restarted or its clock or permissions changed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>What the screen shows.</returns>
	private async Task<AlarmReport> ApplyAsync(AlarmState state, bool isRestore, CancellationToken cancellationToken)
	{
		var allowed = await permissions.ReadAsync(cancellationToken).ConfigureAwait(false);
		var now = clock.GetUtcNow();
		var input = new AlarmInput(state.Snapshot, state.FetchedAtUtc, state.Registry, now, allowed, state.IsEnabled, isRestore);
		var plan = AlarmReconciler.Reconcile(input);
		var leaving = plan.Operations.Where(operation => operation.IsCancel).Select(operation => operation.Alarm with { Phase = AlarmPhase.Cancelling });
		var missed = state.Missed.Concat(plan.Missed).Where(alarm => now - alarm.RingAtUtc <= MissedShownFor).ToList();
		var intended = state with { Registry = plan.Registry with { Alarms = [.. plan.Registry.Alarms, .. leaving] }, Missed = missed };
		await store.WriteAsync(intended, cancellationToken).ConfigureAwait(false);

		var accepted = await PerformAsync(plan.Operations, cancellationToken).ConfigureAwait(false);
		var alarms = plan.Registry.Alarms
			.Select(alarm => accepted.TryGetValue(alarm.RequestCode, out var delivery) ? alarm with { Delivery = delivery } : alarm)
			.ToList();
		var settled = intended with { Registry = plan.Registry with { Alarms = alarms } };
		await store.WriteAsync(settled, cancellationToken).ConfigureAwait(false);
		settled = await NotifyAsync(settled, cancellationToken).ConfigureAwait(false);
		return Report(settled, plan, accepted, allowed);
	}

	/// <summary>
	/// Makes the changes. A refused registration that Android never accepted for this instant leaves no older one behind.
	/// </summary>
	/// <param name="operations">The changes, cancellations first.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The delivery Android accepted, by request code.</returns>
	private async Task<Dictionary<int, AlarmDeliveryStatus>> PerformAsync(IReadOnlyList<AlarmOperation> operations, CancellationToken cancellationToken)
	{
		var accepted = new Dictionary<int, AlarmDeliveryStatus>();
		foreach (var operation in operations)
		{
			var alarm = operation.Alarm;
			if (operation.Register is { } delivery
				&& await scheduler.RegisterAsync(Registration(alarm, delivery), cancellationToken).ConfigureAwait(false))
			{
				accepted[alarm.RequestCode] = delivery;
			}
			else if (operation.IsCancel || alarm.Delivery == AlarmDeliveryStatus.Missing)
			{
				await scheduler.CancelAsync(alarm.RequestCode, alarm.StableId, cancellationToken).ConfigureAwait(false);
			}
		}

		return accepted;
	}

	/// <summary>
	/// Words one registration.
	/// </summary>
	/// <param name="alarm">The entry.</param>
	/// <param name="delivery">How to register it.</param>
	/// <returns>What the server is told about an alarm on this phone: registered or why not.</returns>
	private AlarmRegistration Registration(RegisteredAlarm alarm, AlarmDeliveryStatus delivery) => new(
		alarm.RequestCode,
		alarm.StableId,
		alarm.RingAtUtc,
		alarm.WakeLocal,
		alarm.ZoneId,
		delivery == AlarmDeliveryStatus.Registered,
		localizer["Notification.Alarm.Title"],
		localizer.Format("Notification.Alarm.Body", alarm.WakeLocal.ToString("t", localizer.Culture)))
	{
		SnoozedUntilUtc = alarm.SnoozedUntilUtc,
	};

	/// <summary>
	/// Shows the notices that are still owed.
	/// </summary>
	/// <param name="state">The stored state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The state with the shown notices marked.</returns>
	private async Task<AlarmState> NotifyAsync(AlarmState state, CancellationToken cancellationToken)
	{
		if (state.Missed.All(alarm => alarm.IsNotified))
		{
			return state;
		}

		var missed = new List<MissedAlarm>();
		foreach (var alarm in state.Missed)
		{
			var isNotified = alarm.IsNotified || await scheduler.NotifyMissedAsync(Notice(alarm), cancellationToken).ConfigureAwait(false);
			missed.Add(alarm with { IsNotified = isNotified });
		}

		var notified = state with { Missed = missed };
		await store.WriteAsync(notified, cancellationToken).ConfigureAwait(false);
		return notified;
	}

	/// <summary>
	/// Words the notice of a missed alarm.
	/// </summary>
	/// <param name="alarm">The missed alarm.</param>
	/// <returns>The notification that says an alarm was missed, in the person's language.</returns>
	private MissedAlarmNotice Notice(MissedAlarm alarm) => new(
		alarm.StableId,
		alarm.RingAtUtc,
		localizer["Notification.AlarmMissed.Title"],
		localizer.Format("Notification.AlarmMissed.Body", alarm.WakeLocal.ToString("t", localizer.Culture)));

	/// <summary>
	/// Builds the report; an alarm counts as registered only when Android accepted it in this run.
	/// </summary>
	/// <param name="state">The stored state.</param>
	/// <param name="plan">The plan that was applied.</param>
	/// <param name="accepted">The accepted registrations.</param>
	/// <param name="allowed">What Android allows.</param>
	/// <returns>What the screens show about the alarms after a reconciliation.</returns>
	private static AlarmReport Report(AlarmState state, AlarmPlan plan, Dictionary<int, AlarmDeliveryStatus> accepted, AlarmPermissions allowed)
	{
		var registered = state.Registry.Alarms.Where(alarm => accepted.ContainsKey(alarm.RequestCode)).Select(alarm => (alarm.StableId, alarm.RingAtUtc)).ToHashSet();
		var statuses = plan.Statuses
			.Select(status => registered.Contains((status.Alarm.StableId, status.Alarm.RingAtUtc)) ? status : status with { Delivery = AlarmDeliveryStatus.Missing })
			.ToList();
		List<AlarmWarning> warnings = [.. plan.Warnings];
		if (state.Missed.Count > 0)
		{
			warnings.Add(AlarmWarning.AlarmMissed);
		}

		if (state.IsRestoreRequired)
		{
			warnings.Add(AlarmWarning.RestoreRequired);
		}

		return new AlarmReport(statuses, warnings, allowed, state.FetchedAtUtc, state.IsEnabled) { Missed = state.Missed };
	}

	/// <summary>
	/// Cancels every alarm even when one of them fails, and then fails so that the record is kept for another try.
	/// </summary>
	/// <param name="alarms">The alarms to remove from the platform.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when all are cancelled.</returns>
	/// <exception cref="AggregateException">At least one alarm could not be cancelled.</exception>
	private async Task CancelEachAsync(IReadOnlyList<RegisteredAlarm> alarms, CancellationToken cancellationToken)
	{
		var failures = new List<Exception>();
		foreach (var alarm in alarms)
		{
			try
			{
				await scheduler.CancelAsync(alarm.RequestCode, alarm.StableId, cancellationToken).ConfigureAwait(false);
			}
			catch (Exception exception) when (exception is not OperationCanceledException)
			{
				failures.Add(exception);
			}
		}

		if (failures.Count > 0)
		{
			throw new AggregateException("Some alarms could not be cancelled.", failures);
		}
	}

	/// <summary>
	/// Records an event in the registry. Called under the gate, so no reconciliation runs between an event and its record.
	/// </summary>
	/// <param name="state">The state to change.</param>
	/// <param name="item">What happened.</param>
	/// <returns>The new state, or the same instance when the registration is unknown.</returns>
	private static AlarmState Record(AlarmState state, DeliveryEvent item)
	{
		var entry = state.Registry.Alarms.FirstOrDefault(alarm => alarm.RequestCode == item.RequestCode && alarm.StableId == item.StableId);
		if (entry is null)
		{
			return state;
		}

		var changed = item.Kind switch
		{
			DeliveryEventKind.Delivered => entry with { Phase = AlarmPhase.Ringing },
			DeliveryEventKind.Snoozed => entry with { Phase = AlarmPhase.Snoozed, SnoozedUntilUtc = item.UntilUtc },
			_ => null,
		};
		var alarms = state.Registry.Alarms.Select(alarm => alarm == entry ? changed : alarm).OfType<RegisteredAlarm>().ToList();
		var recorded = state with { Registry = state.Registry with { Alarms = alarms } };
		return item.Kind == DeliveryEventKind.Missed
			? recorded with { Missed = [.. state.Missed, new MissedAlarm(entry.StableId, entry.DueAtUtc, entry.WakeLocal, entry.ZoneId, item.IsNotified)] }
			: recorded;
	}

	/// <summary>
	/// Records what waits in the backlog, and forgets it only once it is stored.
	/// </summary>
	/// <param name="state">The loaded state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The state with the events.</returns>
	private async Task<AlarmState> DrainAsync(AlarmState state, CancellationToken cancellationToken)
	{
		var waiting = backlog?.Waiting() ?? [];
		if (waiting.Count == 0)
		{
			return state;
		}

		var recorded = waiting.Aggregate(state, Record);
		if (!ReferenceEquals(recorded, state))
		{
			await store.WriteAsync(recorded, cancellationToken).ConfigureAwait(false);
		}

		foreach (var item in waiting)
		{
			backlog?.Release(item);
		}

		return recorded;
	}
	#endregion
}
