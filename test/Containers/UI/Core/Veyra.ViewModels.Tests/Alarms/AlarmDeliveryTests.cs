namespace Veyra.ViewModels.Tests.Alarms;

using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what a synchronization does to alarms that are late, delivered, moved, refused, damaged or
///               interrupted.
/// </summary>
public sealed class AlarmDeliveryTests : IDisposable
{
	#region Static Instances
	/// <summary>
	/// What happened to alarms and is not recorded yet.
	/// </summary>
	private readonly FakeBacklog backlog = new();

	/// <summary>
	/// The start of every test.
	/// </summary>
	private static readonly DateTimeOffset Start = new(2026, 12, 29, 6, 0, 0, TimeSpan.Zero);
	#endregion

	#region Fields
	/// <summary>
	/// The controllable time.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Start);

	/// <summary>
	/// The protected file in memory.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The fake server.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The fake Android.
	/// </summary>
	private readonly FakeAlarmPhone phone = new();

	/// <summary>
	/// The session under test or its stand-in.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The coordinator under test.
	/// </summary>
	private readonly AlarmCoordinator coordinator;

	/// <summary>
	/// The approved alarm, one hour after the start.
	/// </summary>
	private readonly AlarmView alarm = View(Start.AddHours(1));
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmDeliveryTests"/> class with one approved alarm..
	/// </summary>
	public AlarmDeliveryTests()
	{
		coordinator = new AlarmCoordinator(file, api, phone, phone, sessions, new FakeLocalizer(), clock, backlog);
		Serve(1, alarm);
	}
	#endregion

	#region Registration Tests
	/// <summary>
	/// Verifies that an alarm Android forgot is registered again by the next synchronization.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_AndroidDroppedAlarm_RegistersAgain()
	{
		await SynchronizeAsync();
		phone.Armed.Clear();

		await SynchronizeAsync();

		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that an alarm accepted earlier but refused now is not reported as registered.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_RefusedInThisRun_ReportsMissing()
	{
		await SynchronizeAsync();
		phone.IsRefusing = true;

		var report = await SynchronizeAsync();

		Assert.Equal(AlarmDeliveryStatus.Missing, Assert.Single(report.Statuses).Delivery);
		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that a refused new time leaves no alarm at the old time.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_MovedAlarmRefused_CancelsTheOldOne()
	{
		await SynchronizeAsync();
		phone.IsRefusing = true;
		Serve(2, alarm with { RingAtUtc = alarm.RingAtUtc.AddHours(1) });

		var report = await SynchronizeAsync();

		Assert.Empty(phone.Armed);
		Assert.Equal(AlarmDeliveryStatus.Missing, Assert.Single(report.Statuses).Delivery);
	}
	#endregion

	#region Late Alarm Tests
	/// <summary>
	/// Verifies that a due alarm that was not delivered is kept and rings at once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_DueUndelivered_RegistersToRingAtOnce()
	{
		await SynchronizeAsync();
		phone.Armed.Clear();
		clock.Advance(TimeSpan.FromMinutes(90));
		Serve(1);

		var report = await SynchronizeAsync();

		Assert.Equal(alarm.RingAtUtc, Assert.Single(phone.Armed.Values).RingAtUtc);
		Assert.Empty(phone.Cancelled);
		Assert.Empty(report.Missed);
	}

	/// <summary>
	/// Verifies that an alarm more than half an hour late is shown as missed and announced once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_TooLate_ReportsMissedOnce()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromMinutes(91));
		Serve(1);

		await SynchronizeAsync();
		var report = await SynchronizeAsync();

		Assert.Equal(alarm.StableId, Assert.Single(report.Missed).StableId);
		Assert.Contains(AlarmWarning.AlarmMissed, report.Warnings);
		Assert.Single(phone.Notices);
		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that a ringing alarm survives a synchronization.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_Ringing_IsNotCancelled()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromMinutes(100));
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId));
		Serve(2);

		var report = await SynchronizeAsync();

		Assert.Empty(phone.Cancelled);
		Assert.Empty(report.Missed);
		Assert.Single(phone.Registered);
	}

	/// <summary>
	/// Verifies that a snoozed alarm survives and is registered at its snooze time, keeping the approved instant.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_Snoozed_RegistersTheSnoozeAgain()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromMinutes(60));
		var until = clock.GetUtcNow().AddMinutes(9);
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Snoozed, 1, alarm.StableId, until));
		phone.Armed.Clear();
		Serve(2);

		await SynchronizeAsync();

		var armed = Assert.Single(phone.Armed.Values);
		Assert.Equal((alarm.RingAtUtc, until), (armed.RingAtUtc, armed.SnoozedUntilUtc));
		Assert.Empty(phone.Cancelled);
	}

	/// <summary>
	/// Verifies that moving the time of a ringing occurrence registers the new time beside it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_MovedWhileRinging_KeepsBoth()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromMinutes(60));
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId));
		Serve(2, alarm with { RingAtUtc = Start.AddDays(1) });

		await SynchronizeAsync();

		Assert.Equal(2, phone.Armed.Count);
		Assert.Empty(phone.Cancelled);
	}

	/// <summary>
	/// Verifies that an alarm left ringing by a service that is gone ends as missed, never as nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_RingingPastTheLimit_ReportsMissed()
	{
		await SynchronizeAsync();
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId));
		clock.Advance(TimeSpan.FromHours(6));
		Serve(2);

		var report = await SynchronizeAsync();

		Assert.Equal(alarm.StableId, Assert.Single(report.Missed).StableId);
		Assert.Single(phone.Notices);
	}

	/// <summary>
	/// Verifies that withdrawing the plan also ends a ringing alarm.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_PlanWithdrawnWhileRinging_Cancels()
	{
		await SynchronizeAsync();
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId));
		api.Failures.Enqueue(new ApiError(403, ApiError.FeatureDisabledCode, "Off."));

		await SynchronizeAsync();

		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that a dismissed alarm is neither cancelled later nor reported as missed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Dismissal_ThenSynchronize_ForgetsTheAlarm()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromHours(2));
		await RecordAsync(new DeliveryEvent(DeliveryEventKind.Dismissed, 1, alarm.StableId));
		Serve(1);

		var report = await SynchronizeAsync();

		Assert.Empty(report.Missed);
		Assert.Empty(phone.Cancelled);
	}
	#endregion

	#region Damage And Account Tests
	/// <summary>
	/// Verifies that a damaged file cancels the whole code range, asks for a restore and keeps asking after a restart.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RestoreAsync_DamagedFile_CancelsRangeAndReports()
	{
		await SynchronizeAsync();
		file.IsDamaged = true;

		var report = await coordinator.RestoreAsync(default);
		var again = await coordinator.RestoreAsync(default);

		Assert.Equal((1, AlarmReconciler.MaximumRequestCode), Assert.Single(phone.Ranges));
		Assert.Empty(phone.Armed);
		Assert.Contains(AlarmWarning.RestoreRequired, report.Warnings);
		Assert.Contains(AlarmWarning.RestoreRequired, again.Warnings);
	}

	/// <summary>
	/// Verifies that a synchronization after damage registers again and clears the warning.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_AfterDamage_CancelsRangeBeforeRegistering()
	{
		file.Content = [1, 2, 3];

		var report = await SynchronizeAsync();

		Assert.Single(phone.Ranges);
		Assert.Single(phone.Armed);
		Assert.DoesNotContain(AlarmWarning.RestoreRequired, report.Warnings);
	}

	/// <summary>
	/// Verifies that the alarms of another account are cancelled and not shown.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RestoreAsync_OtherAccount_CancelsItsAlarms()
	{
		await SynchronizeAsync();
		sessions.AccountId = Guid.NewGuid();

		var report = await coordinator.RestoreAsync(default);

		Assert.Empty(phone.Armed);
		Assert.Empty(report.Statuses);
	}
	#endregion

	#region Interruption Tests
	/// <summary>
	/// Verifies that a stop during registration leaves the intention on disk and the next run completes it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_StoppedWhileRegistering_NextRestoreRegisters()
	{
		phone.IsStopping = true;
		await Assert.ThrowsAsync<InvalidOperationException>(SynchronizeAsync);
		phone.IsStopping = false;

		await coordinator.RestoreAsync(default);

		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that a stop during a cancellation is repaired without ringing or missing the withdrawn alarm.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_StoppedWhileCancelling_NextRunCancels()
	{
		await SynchronizeAsync();
		phone.IsStopping = true;
		Serve(2);
		await Assert.ThrowsAsync<InvalidOperationException>(SynchronizeAsync);
		phone.IsStopping = false;
		clock.Advance(TimeSpan.FromHours(3));

		var report = await coordinator.RestoreAsync(default);

		Assert.Empty(phone.Armed);
		Assert.Empty(report.Missed);
	}
	#endregion

	#region Unreadable Server Tests
	/// <summary>
	/// Verifies that an unreadable schedule keeps the registered alarms and asks for an update.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_UnreadableAnswer_KeepsAlarmsAndAsksUpdate()
	{
		await SynchronizeAsync();
		api.Failures.Enqueue(ApiError.Unreadable(200));

		var report = await SynchronizeAsync();

		Assert.Single(phone.Armed);
		Assert.Contains(AlarmWarning.UpdateRequired, report.Warnings);
	}

	/// <summary>
	/// Verifies that an unknown clock change still registers the approved instant and asks for an update.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_UnknownClockChange_RegistersAndAsksUpdate()
	{
		Serve(2, alarm with { ClockChange = (ClockChange)(-1) });

		var report = await SynchronizeAsync();

		Assert.Single(phone.Armed);
		Assert.Contains(AlarmWarning.UpdateRequired, report.Warnings);
	}

	/// <summary>
	/// Verifies that an answer that arrives after sign-out registers nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_SignedOutWhileFetching_RegistersNothing()
	{
		api.OnSend = () => sessions.State = SessionState.SignedOut;

		Assert.Null(await coordinator.SynchronizeAsync(default));
		Assert.Empty(phone.Armed);
		Assert.Null(file.Content);
	}

	/// <summary>
	/// Verifies that a snooze that waits to be recorded is not cancelled as a missed alarm.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task SynchronizeAsync_WaitingSnoozeLongAfterTheWakeTime_KeepsTheAlarm()
	{
		await SynchronizeAsync();
		var until = alarm.RingAtUtc.AddMinutes(45);
		backlog.Items.Add(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId));
		backlog.Items.Add(new DeliveryEvent(DeliveryEventKind.Snoozed, 1, alarm.StableId, until));
		clock.Advance(TimeSpan.FromMinutes(100));
		Serve(2);
		var report = await SynchronizeAsync();
		Assert.Empty(report.Missed);
		Assert.Empty(phone.Cancelled);
		Assert.Equal(until, Assert.Single(phone.Armed.Values).SnoozedUntilUtc);
		Assert.Empty(backlog.Items);
	}

	/// <summary>
	/// Verifies that an alarm that got no answer is shown as missed and announced once.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task SynchronizeAsync_WaitingMissedAlarm_ShowsItWithoutASecondNotice()
	{
		await SynchronizeAsync();
		clock.Advance(TimeSpan.FromMinutes(100));
		backlog.Items.Add(new DeliveryEvent(DeliveryEventKind.Missed, 1, alarm.StableId, IsNotified: true));
		Serve(2);
		var report = await SynchronizeAsync();
		Assert.Equal(alarm.StableId, Assert.Single(report.Missed).StableId);
		Assert.Contains(AlarmWarning.AlarmMissed, report.Warnings);
		Assert.Empty(phone.Notices);
	}

	/// <summary>
	/// Verifies that events stay waiting when the state that records them cannot be written.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ApplyWaitingAsync_WriteFails_KeepsTheEvents()
	{
		await SynchronizeAsync();
		file.IsFull = true;

		await Assert.ThrowsAsync<IOException>(() => RecordAsync(new DeliveryEvent(DeliveryEventKind.Delivered, 1, alarm.StableId)));

		Assert.Single(backlog.Items);
	}

	/// <summary>
	/// Verifies that a stored file that cannot be opened for a moment cancels nothing.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task SynchronizeAsync_ProtectorFailsForAMoment_KeepsTheAlarms()
	{
		await SynchronizeAsync();
		var stored = file.Content;
		file.IsUnavailable = true;
		await Assert.ThrowsAsync<IOException>(SynchronizeAsync);
		Assert.Empty(phone.Ranges);
		Assert.Empty(phone.Cancelled);
		Assert.Single(phone.Armed);
		Assert.Equal(stored, file.Content);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => coordinator.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates an approved alarm.
	/// </summary>
	/// <param name="ringAtUtc">The moment the alarm rings.</param>
	/// <returns>A future alarm that rings at that moment.</returns>
	private static AlarmView View(DateTimeOffset ringAtUtc) =>
		new(Guid.NewGuid(), DateOnly.FromDateTime(ringAtUtc.UtcDateTime), new TimeOnly(7, 0), "Europe/Brussels", ringAtUtc, ClockChange.None);

	/// <summary>
	/// Sets what the server answers next.
	/// </summary>
	/// <param name="revision">The revision of the schedule the server gives.</param>
	/// <param name="alarms">The alarms of that schedule.</param>
	private void Serve(int revision, params AlarmView[] alarms) => api.Answers[Endpoints.Alarms().Path] = new AlarmSchedule(revision, alarms);

	/// <summary>
	/// Synchronizes and requires a report.
	/// </summary>
	/// <returns>What the coordinator reported.</returns>
	private async Task<AlarmReport> SynchronizeAsync() => Assert.IsType<AlarmReport>(await coordinator.SynchronizeAsync(default).ConfigureAwait(false));

	/// <summary>
	/// Puts an event in the backlog and has it recorded.
	/// </summary>
	/// <param name="item">The event.</param>
	/// <returns>A task that completes when it is recorded.</returns>
	private Task RecordAsync(DeliveryEvent item)
	{
		backlog.Items.Add(item);
		return coordinator.ApplyWaitingAsync(default);
	}
	#endregion
}
