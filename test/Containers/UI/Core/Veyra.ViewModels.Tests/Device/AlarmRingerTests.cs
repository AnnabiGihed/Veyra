namespace Veyra.ViewModels.Tests.Device;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that every delivered alarm sounds, waits for the person or is missed, and that stale actions touch
///               nothing.
/// </summary>
public sealed class AlarmRingerTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The instant the tests start at.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 6, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The folder of the alarm book.
	/// </summary>
	private readonly string folder = Directory.CreateTempSubdirectory().FullName;

	/// <summary>
	/// The occurrence under test.
	/// </summary>
	private readonly Guid id = Guid.NewGuid();

	/// <summary>
	/// The controllable clock.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Now);

	/// <summary>
	/// The phone.
	/// </summary>
	private readonly FakeAlarmPlatform phone = new();

	/// <summary>
	/// The alarm book.
	/// </summary>
	private readonly AlarmBook book;

	/// <summary>
	/// The registrar.
	/// </summary>
	private readonly AlarmRegistrar registrar;

	/// <summary>
	/// The ringer under test.
	/// </summary>
	private readonly AlarmRinger ringer;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmRingerTests"/> class.
	/// </summary>
	public AlarmRingerTests()
	{
		book = new AlarmBook(Path.Combine(folder, "book.json"));
		registrar = new AlarmRegistrar(book, phone, clock, NullLogger<AlarmRegistrar>.Instance);
		ringer = new AlarmRinger(book, registrar, phone, clock, NullLogger<AlarmRinger>.Instance);
	}
	#endregion

	#region Delivery Tests
	/// <summary>
	/// Verifies that the backup never rings an alarm that already sounds or sounded.
	/// </summary>
	[Fact]
	public void Deliver_BackupAfterTheAlarmSounded_IsIgnored()
	{
		Arm(1, id);
		Assert.NotNull(Deliver());
		Start(1, id);
		Assert.Null(DeliverBackup());
		ringer.Sounded(1, id);
		ringer.Abandon();
		Assert.Empty(phone.Backups);
		Assert.Null(DeliverBackup());
	}

	/// <summary>
	/// Verifies that a delivery that died before anything sounded is brought back by the backup.
	/// </summary>
	[Fact]
	public void Deliver_BackupAfterADeliveryThatNeverSounded_Rings()
	{
		Arm(1, id);
		Deliver();
		Assert.Single(phone.Backups);
		Assert.NotNull(DeliverBackup());
	}

	/// <summary>
	/// Verifies that an alarm may still ring until the end of the late window and not after it.
	/// </summary>
	[Fact]
	public void IsTooLate_AroundTheLateWindow_ChangesAfterItsEnd()
	{
		Arm(1, id);
		var alarm = Assert.Single(book.All());

		clock.SetUtcNow(alarm.NextRingUtc + AlarmBook.LateLimit);
		Assert.False(ringer.IsTooLate(alarm));
		clock.Advance(TimeSpan.FromSeconds(1));
		Assert.True(ringer.IsTooLate(alarm));
	}

	/// <summary>
	/// Verifies that the backup rings when the alarm itself never arrived.
	/// </summary>
	[Fact]
	public void Deliver_BackupAlone_Rings()
	{
		Arm(1, id);
		Assert.NotNull(DeliverBackup());
		Assert.Equal(DeliveryEventKind.Delivered, Assert.Single(book.Waiting()).Kind);
	}

	/// <summary>
	/// Verifies that the next instant of a postponed alarm has its own backup.
	/// </summary>
	[Fact]
	public void Deliver_BackupAfterASnooze_RingsTheNewInstant()
	{
		Arm(1, id);
		Deliver();
		ringer.Sounded(1, id);
		ringer.Snooze(1, id);
		Assert.NotNull(DeliverBackup());
	}

	/// <summary>
	/// Verifies that an alarm that is armed again after a restart has a working backup.
	/// </summary>
	[Fact]
	public void Deliver_BackupAfterARearm_Rings()
	{
		Arm(1, id);
		Deliver();
		ringer.Sounded(1, id);
		registrar.ArmStored(null);
		Assert.Single(phone.Backups);
		Assert.NotNull(DeliverBackup());
	}

	/// <summary>
	/// Verifies that a start of the app rings a due alarm that never sounded, and leaves one that sounded or waits alone.
	/// </summary>
	[Fact]
	public void RecoverSilent_DueAlarms_ArmsOnlyTheOneThatNeverSounded()
	{
		var sounded = Guid.NewGuid();
		var shown = Guid.NewGuid();
		Arm(1, id);
		Arm(2, sounded);
		Arm(3, shown);
		ringer.Sounded(2, sounded);
		ringer.FallBack(book.Find(3, shown)!);
		phone.Armed.Clear();
		clock.Advance(TimeSpan.FromMinutes(2));
		registrar.RecoverSilent(null);
		Assert.Equal(1, Assert.Single(phone.Armed).Key);
		Assert.Empty(phone.Missed);
	}

	/// <summary>
	/// Verifies that an alarm that never sounded and arrives past the late window is missed.
	/// </summary>
	[Fact]
	public void Deliver_PastTheLateWindow_IsMissedWithANotice()
	{
		Arm(1, id);
		clock.Advance(AlarmBook.LateLimit + TimeSpan.FromMinutes(1));
		Assert.Null(DeliverBackup());
		Assert.Single(phone.Missed);
		Assert.Equal(DeliveryEventKind.Missed, book.Waiting()[^1].Kind);
	}

	/// <summary>
	/// Verifies that an alarm still rings, with the stand-in words, when the book stays unreadable.
	/// </summary>
	[Fact]
	public void Deliver_BookUnreadable_RingsTheStandIn()
	{
		Arm(1, id);
		using var held = new FileStream(Path.Combine(folder, "book.json"), FileMode.Open, FileAccess.Read, FileShare.None);
		var alarm = ringer.Deliver(1, id, Alarm(1, id) with { Title = "Neutral" });
		Assert.Equal("Neutral", alarm?.Title);
		Assert.NotNull(ringer.Start(1, id, Alarm(1, id)));
	}
	#endregion

	#region Fallback Tests
	/// <summary>
	/// Verifies that an alarm that may not sound is shown and waits for the person, neither dismissed nor shown twice.
	/// </summary>
	[Fact]
	public void SoundOrFallBack_CannotRing_WaitsForThePerson()
	{
		Arm(1, id);
		phone.CanRing = false;
		Assert.False(ringer.SoundOrFallBack(Deliver()!));
		Assert.Single(phone.Notifications);
		Assert.Equal(DeliveryEventKind.Delivered, Assert.Single(book.Waiting()).Kind);
		Assert.NotNull(Assert.Single(book.All()).NotifiedAtUtc);
		Assert.Null(DeliverBackup());
		Assert.Equal(Now + AlarmRegistrar.NoticeLimit, phone.Expiries[id]);
		Assert.Empty(phone.Missed);
	}

	/// <summary>
	/// Verifies that a shown alarm nobody reacts to is missed, and its notification removed.
	/// </summary>
	[Fact]
	public void Expire_NotificationUnanswered_IsMissed()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		clock.Advance(AlarmRegistrar.NoticeLimit);
		ringer.Expire(1, id, Alarm(1, id));
		Assert.Empty(phone.Notifications);
		Assert.Single(phone.Missed);
		Assert.Equal(DeliveryEventKind.Missed, book.Waiting()[^1].Kind);
	}

	/// <summary>
	/// Verifies that a time limit left over after a snooze leaves the snoozed notice and the alarm alone.
	/// </summary>
	[Fact]
	public void Expire_AfterASnooze_KeepsTheNoticeAndTheAlarm()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		ringer.Snooze(1, id);
		phone.Notifications.Add((1, id));
		clock.Advance(AlarmRegistrar.NoticeLimit);
		ringer.Expire(1, id, Alarm(1, id));
		Assert.Single(phone.Notifications);
		Assert.Empty(phone.Missed);
		Assert.Single(book.All());
	}

	/// <summary>
	/// Verifies that a time limit that comes early is armed again for the rest of the time.
	/// </summary>
	[Fact]
	public void Expire_TooEarly_ArmsTheCheckAgain()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		phone.Expiries.Clear();
		clock.Advance(TimeSpan.FromMinutes(4));
		ringer.Expire(1, id, Alarm(1, id));
		Assert.Equal(Now + AlarmRegistrar.NoticeLimit, phone.Expiries[id]);
		Assert.Single(phone.Notifications);
		Assert.Empty(phone.Missed);
	}

	/// <summary>
	/// Verifies that cancelling everything removes a book that stays unreadable, so that a reset can finish.
	/// </summary>
	[Fact]
	public void Cancel_EverythingWithAnUnreadableBook_RemovesTheBook()
	{
		Arm(1, id);
		var path = Path.Combine(folder, "book.json");

		// Nobody can read the book, but it can be removed. Only Windows needs the permission to share for that.
		var share = OperatingSystem.IsWindows() ? FileShare.Delete : FileShare.None;
		using (new FileStream(path, FileMode.Open, FileAccess.Read, share))
		{
			registrar.Cancel(0, AlarmReconciler.MaximumRequestCode);
		}

		Assert.False(File.Exists(path));
		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that an alarm the phone refuses to cancel is reported and the book kept.
	/// </summary>
	[Fact]
	public void Cancel_PhoneRefuses_IsReported()
	{
		Arm(1, id);
		phone.RefusesDisarm = true;
		Assert.Throws<InvalidOperationException>(() => registrar.Cancel(0, AlarmReconciler.MaximumRequestCode));
		Assert.Single(book.All());
	}

	/// <summary>
	/// Verifies that the end of the time limit never sounds again when the book cannot be read.
	/// </summary>
	[Fact]
	public void Expire_BookUnreadable_EndsTheSoundAndDisarmsNothing()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		var armed = phone.Armed.Count;
		using var held = Hold();
		ringer.Expire(1, id, Alarm(1, id));
		Assert.Empty(phone.Notifications);
		Assert.Single(phone.Missed);
		Assert.Equal(armed, phone.Armed.Count);
	}

	/// <summary>
	/// Verifies that a notification that left after its time limit counts as missed, never as dismissed.
	/// </summary>
	[Fact]
	public void Swiped_AfterTheTimeLimit_IsMissed()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		clock.Advance(AlarmRegistrar.NoticeLimit);
		Assert.Equal(AlarmOutcomeKind.Missed, ringer.Swiped(1, id).Kind);
		Assert.Equal(DeliveryEventKind.Missed, book.Waiting()[^1].Kind);
	}

	/// <summary>
	/// Verifies that the person swiping a notification away in time dismisses the alarm.
	/// </summary>
	[Fact]
	public void Swiped_InTime_IsDismissed()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		Assert.Equal(AlarmOutcomeKind.Dismissed, ringer.Swiped(1, id).Kind);
		Assert.Empty(phone.Notifications);
	}

	/// <summary>
	/// Verifies that a fallback notification gets its time limit even when the book cannot be written.
	/// </summary>
	[Fact]
	public void FallBack_BookCannotBeWritten_StillArmsTheTimeLimit()
	{
		Arm(1, id);
		var alarm = Deliver()!;
		BlockWrites();
		ringer.FallBack(alarm);
		Assert.Single(phone.Notifications);
		Assert.Equal(Now + AlarmRegistrar.NoticeLimit, phone.Expiries[id]);
		Assert.Single(phone.Backups);
	}

	/// <summary>
	/// Verifies that the screen of a notification finds its alarm also before the notification was noted, and no longer
	/// after the alarm ended.
	/// </summary>
	[Fact]
	public void FindShown_DueAlarm_IsFoundUntilItEnds()
	{
		Arm(1, id);
		Assert.NotNull(ringer.FindShown(1, id, Alarm(1, id)));
		ringer.Dismiss(1, id);
		Assert.Null(ringer.FindShown(1, id, Alarm(1, id)));
	}

	/// <summary>
	/// Verifies that a backup for an alarm that no longer exists ends what it left on the phone.
	/// </summary>
	[Fact]
	public void Deliver_BackupForAnAbsentAlarm_ClearsItsNotification()
	{
		phone.Notifications.Add((1, id));
		Assert.Null(DeliverBackup());
		Assert.Empty(phone.Notifications);
	}

	/// <summary>
	/// Verifies that an old notification ends itself and leaves the alarm that now has its request code.
	/// </summary>
	[Fact]
	public void Dismiss_OldOccurrenceWithNotification_ClearsOnlyItsOwn()
	{
		var next = Guid.NewGuid();
		Arm(1, next);
		phone.Notifications.Add((1, id));
		phone.Notifications.Add((1, next));
		ringer.Dismiss(1, id);
		Assert.Equal((1, next), Assert.Single(phone.Notifications));
		Assert.Single(phone.Armed);
		Assert.Single(phone.Backups);
	}

	/// <summary>
	/// Verifies that Dismiss ends a notification when the book cannot be read, and cancels no alarm on a guess.
	/// </summary>
	[Fact]
	public void Dismiss_BookUnreadable_ClearsTheNotificationAndDisarmsNothing()
	{
		Arm(1, id);
		phone.Notifications.Add((1, id));
		using var held = Hold();
		ringer.Dismiss(1, id);
		Assert.Empty(phone.Notifications);
		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that Dismiss stops a stand-in that sounds while the book cannot be read.
	/// </summary>
	[Fact]
	public void Dismiss_StandInSounding_StopsIt()
	{
		using var held = Hold();
		ringer.Start(1, id, Alarm(1, id));
		Assert.Equal(AlarmOutcomeKind.Dismissed, ringer.Dismiss(1, id).Kind);
		Assert.Null(ringer.Ringing);
	}

	/// <summary>
	/// Verifies that Dismiss ends a notification when the book cannot be written.
	/// </summary>
	[Fact]
	public void Dismiss_BookCannotBeWritten_ClearsTheNotification()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		BlockWrites();
		ringer.Dismiss(1, id);
		Assert.Empty(phone.Notifications);
	}

	/// <summary>
	/// Verifies that ending an occurrence as missed never cancels the alarm of another one with its request code.
	/// </summary>
	[Fact]
	public void Miss_CodeHeldByAnotherOccurrence_KeepsItsAlarm()
	{
		Arm(1, id);
		registrar.Miss(Alarm(1, Guid.NewGuid()));
		Assert.Single(phone.Armed);
		Assert.Single(phone.Backups);
	}

	/// <summary>
	/// Verifies that a notification that cannot be posted counts as missed, never as dismissed.
	/// </summary>
	[Fact]
	public void FallBack_NotificationsBlocked_IsMissedAndNotAnnounced()
	{
		Arm(1, id);
		phone.BlocksNotifications = true;
		ringer.FallBack(Deliver()!);
		var last = book.Waiting()[^1];
		Assert.Equal((DeliveryEventKind.Missed, false), (last.Kind, last.IsNotified));
		Assert.Empty(book.All());
	}
	#endregion

	#region Restart Tests
	/// <summary>
	/// Verifies that a notification still on the phone is neither posted again nor given a new time limit.
	/// </summary>
	[Fact]
	public void ArmStored_NotificationStillShown_KeepsItAndItsTimeLimit()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		phone.Armed.Clear();
		clock.Advance(TimeSpan.FromMinutes(4));
		registrar.ArmStored(null);
		Assert.Empty(phone.Armed);
		Assert.Equal(Now + AlarmRegistrar.NoticeLimit, phone.Expiries[id]);
		Assert.NotNull(Assert.Single(book.All()).NotifiedAtUtc);
	}

	/// <summary>
	/// Verifies that a notification a restart removed is shown again.
	/// </summary>
	[Fact]
	public void ArmStored_NotificationGone_RingsAgain()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		phone.Notifications.Clear();
		phone.Armed.Clear();
		registrar.ArmStored(null);
		Assert.Single(phone.Armed);
		Assert.NotNull(Deliver());
	}

	/// <summary>
	/// Verifies that a notification whose time limit passed is missed rather than started over.
	/// </summary>
	[Fact]
	public void ArmStored_NotificationExpired_IsMissed()
	{
		Arm(1, id);
		ringer.FallBack(Deliver()!);
		phone.Armed.Clear();
		clock.Advance(AlarmRegistrar.NoticeLimit);
		registrar.ArmStored(null);
		Assert.Empty(phone.Armed);
		Assert.Single(phone.Missed);
		Assert.Empty(phone.Notifications);
	}
	#endregion

	#region Sounding Tests
	/// <summary>
	/// Verifies that a redelivery for a postponed alarm neither rings early nor uses a snooze.
	/// </summary>
	[Fact]
	public void Start_SnoozedAlarmBeforeItsTime_StartsNothing()
	{
		Arm(1, id);
		Start(1, id);
		ringer.Snooze(1, id);
		Assert.Null(Start(1, id));
		Assert.Equal(1, Assert.Single(book.All()).Snoozes);
	}

	/// <summary>
	/// Verifies that a restarted service sounds the alarm that was still open.
	/// </summary>
	[Fact]
	public void Start_RedeliveryAfterTheProcessDied_RingsAgain()
	{
		Arm(1, id);
		Start(1, id);
		ringer.Sounded(1, id);
		var restarted = new AlarmRinger(book, registrar, phone, clock, NullLogger<AlarmRinger>.Instance);
		Assert.NotNull(restarted.Start(1, id, Alarm(1, id)));
	}

	/// <summary>
	/// Verifies that a redelivery for an ended alarm does not sound.
	/// </summary>
	[Fact]
	public void Start_AlarmThatEnded_StartsNothing()
	{
		Arm(1, id);
		ringer.Dismiss(1, id);
		Assert.Null(Start(1, id));
	}

	/// <summary>
	/// Verifies that a sounding alarm whose service is gone is missed, never dropped.
	/// </summary>
	[Fact]
	public void Abandon_WhileSounding_IsMissed()
	{
		Arm(1, id);
		Start(1, id);
		ringer.Abandon();
		Assert.Null(ringer.Ringing);
		Assert.Single(phone.Missed);
		Assert.Equal(DeliveryEventKind.Missed, book.Waiting()[^1].Kind);
	}

	/// <summary>
	/// Verifies that cancelling the sounding alarm says that its sound has to stop, without calling it missed.
	/// </summary>
	[Fact]
	public void Cancel_SoundingAlarm_StopsIt()
	{
		Arm(1, id);
		Start(1, id);
		Assert.False(ringer.Cancel(2, 5));
		Assert.True(ringer.Cancel(1, 1));
		ringer.Abandon();
		Assert.Empty(phone.Missed);
		Assert.Empty(book.All());
	}

	/// <summary>
	/// Verifies that a cancellation arriving while a start is between reading the alarm and recording that it sounds is not
	/// lost: it waits for the start and then silences it.
	/// </summary>
	/// <returns>A task that completes when the cancellation ran.</returns>
	[Fact]
	public async Task Cancel_WhileAStartIsUnderWay_SilencesIt()
	{
		Arm(1, id);
		var hooked = new HookedClock(Now);
		var interleaved = new AlarmRinger(book, registrar, phone, hooked, NullLogger<AlarmRinger>.Instance);
		Task<bool>? cancelling = null;

		// The start asks for the time after it read the book, to see whether the alarm is early.
		hooked.OnNextRead = () =>
		{
			cancelling = Task.Factory.StartNew(() => interleaved.Cancel(1, 1), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			Assert.False(((IAsyncResult)cancelling).AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(500)), "The cancellation did not wait for the start.");
		};
		Assert.NotNull(interleaved.Start(1, id, Alarm(1, id)));
		Assert.NotNull(cancelling);
		Assert.True(await cancelling);
		Assert.Null(interleaved.Ringing);
		Assert.Empty(book.All());
	}

	/// <summary>
	/// Verifies that an old notification action ends only its own alarm.
	/// </summary>
	[Fact]
	public void Dismiss_OtherAlarmWhileSounding_KeepsTheSoundingOne()
	{
		var other = Guid.NewGuid();
		Arm(1, id);
		Arm(2, other);
		Start(2, other);
		ringer.Dismiss(1, id);
		Assert.Equal(2, ringer.Ringing?.RequestCode);
		Assert.Equal(2, Assert.Single(book.All()).RequestCode);
	}

	/// <summary>
	/// Verifies that postponing another alarm does not stop the sound.
	/// </summary>
	[Fact]
	public void Snooze_OtherAlarmWhileSounding_KeepsTheSoundingOne()
	{
		var other = Guid.NewGuid();
		Arm(1, id);
		Arm(2, other);
		Start(2, other);
		Assert.Equal(AlarmOutcomeKind.Snoozed, ringer.Snooze(1, id).Kind);
		Assert.Equal(2, ringer.Ringing?.RequestCode);
	}

	/// <summary>
	/// Verifies that a stale action cannot disarm the alarm that now has its request code.
	/// </summary>
	[Fact]
	public void Dismiss_CodeReusedByAnotherOccurrence_TouchesNothing()
	{
		Arm(1, id);
		var stale = ringer.Dismiss(1, Guid.NewGuid());
		Assert.Equal(AlarmOutcomeKind.None, stale.Kind);
		Assert.Single(phone.Armed);
		Assert.Empty(book.Waiting());
	}

	/// <summary>
	/// Verifies that the record of a snooze is stored at once with the alarm.
	/// </summary>
	[Fact]
	public void Snooze_Accepted_KeepsTheEventWithTheChange()
	{
		Arm(1, id);
		ringer.Snooze(1, id);
		var item = Assert.Single(book.Waiting());
		Assert.Equal((DeliveryEventKind.Snoozed, Now + AlarmBook.SnoozeLength), (item.Kind, item.UntilUtc));
		Assert.Equal(Now + AlarmBook.SnoozeLength, phone.Armed[1].At);
	}

	/// <summary>
	/// Verifies that silence after the last snooze counts as missed, never as dismissed.
	/// </summary>
	[Fact]
	public void Unanswered_AfterTheLastSnooze_IsMissedWithANotice()
	{
		Arm(1, id);
		Start(1, id);
		for (var count = 0; count < AlarmBook.MaximumSnoozes; count++)
		{
			ringer.Unanswered(1, id);
			clock.Advance(AlarmBook.SnoozeLength);
			Start(1, id);
		}

		var outcome = ringer.Unanswered(1, id);
		Assert.Equal(AlarmOutcomeKind.Missed, outcome.Kind);
		Assert.Single(phone.Missed);
		Assert.Equal(DeliveryEventKind.Missed, book.Waiting()[^1].Kind);
		Assert.True(book.Waiting()[^1].IsNotified);
		Assert.Null(ringer.Ringing);
	}

	/// <summary>
	/// Verifies that an old snooze button cannot end an alarm.
	/// </summary>
	[Fact]
	public void Snooze_AfterTheLastSnooze_ChangesNothing()
	{
		Arm(1, id);
		for (var count = 0; count < AlarmBook.MaximumSnoozes; count++)
		{
			ringer.Snooze(1, id);
		}

		Assert.Equal(AlarmOutcomeKind.None, ringer.Snooze(1, id).Kind);
		Assert.Single(book.All());
	}

	/// <summary>
	/// Verifies that an alarm another one takes over from is postponed, not dismissed.
	/// </summary>
	[Fact]
	public void Start_SecondAlarm_LeavesTheFirstUnanswered()
	{
		var other = Guid.NewGuid();
		Arm(1, id);
		Arm(2, other);
		Start(1, id);
		var start = Start(2, other);
		Assert.Equal(AlarmOutcomeKind.Snoozed, start?.Displaced.Kind);
		Assert.Equal(2, ringer.Ringing?.RequestCode);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Directory.Delete(folder, recursive: true);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes the book unreadable for as long as the returned stream is open.
	/// </summary>
	/// <returns>The stream that holds it.</returns>
	private FileStream Hold() => new(Path.Combine(folder, "book.json"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

	/// <summary>
	/// Lets the book be read but no longer written.
	/// </summary>
	private void BlockWrites() => Directory.CreateDirectory(Path.Combine(folder, "book.json.tmp"));

	/// <summary>
	/// Makes a wake alarm that is due now.
	/// </summary>
	/// <param name="code">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>The alarm.</returns>
	private static ArmedAlarm Alarm(int code, Guid stableId) => new(code, stableId, Now, new TimeOnly(7, 0), "Europe/Brussels", true, "Title", "Body");

	/// <summary>
	/// Keeps and arms a due alarm.
	/// </summary>
	/// <param name="code">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	private void Arm(int code, Guid stableId) => registrar.Arm(book.Put(Alarm(code, stableId)), Now);

	/// <summary>
	/// Delivers the alarm under test.
	/// </summary>
	/// <returns>The alarm to sound or show, or null.</returns>
	private ArmedAlarm? Deliver() => ringer.Deliver(1, id, Alarm(1, id));

	/// <summary>
	/// Delivers the backup of the alarm under test.
	/// </summary>
	/// <returns>The alarm to sound or show, or null.</returns>
	private ArmedAlarm? DeliverBackup() => ringer.DeliverBackup(1, id, Alarm(1, id));

	/// <summary>
	/// Starts to sound an alarm.
	/// </summary>
	/// <param name="code">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>The start, or null.</returns>
	private RingStart? Start(int code, Guid stableId) => ringer.Start(code, stableId, Alarm(code, stableId));
	#endregion
}
