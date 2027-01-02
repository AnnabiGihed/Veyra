namespace Veyra.ViewModels.Device;

using Microsoft.Extensions.Logging;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides what a delivery, a snooze, a dismissal or silence means for an alarm, so that every alarm either
///               sounds, waits for the person or is reported as missed. Calls come from Android's main thread and from
///               the thread pool, so every change of what sounds is made one at a time.
/// </summary>
/// <param name="book">Keeps the alarms and what happened to them.</param>
/// <param name="registrar">Arms, cancels and ends alarms.</param>
/// <param name="platform">Cancels and notifies on the phone.</param>
/// <param name="clock">Tells the current instant.</param>
/// <param name="logger">Records the type of a failure the ringer carries on after.</param>
public sealed partial class AlarmRinger(AlarmBook book, AlarmRegistrar registrar, IAlarmPlatform platform, TimeProvider clock, ILogger<AlarmRinger> logger)
{
	#region Static Instances
	/// <summary>
	/// How much before its time a delivery still counts as due.
	/// </summary>
	private static readonly TimeSpan EarlyTolerance = TimeSpan.FromSeconds(30);
	#endregion

	#region Fields
	/// <summary>
	/// Held from reading what an alarm is to recording what sounds, so that a cancellation cannot fall in between. It may
	/// be entered again by the thread that holds it, and nothing called while it is held calls back into the ringer from
	/// another thread.
	/// </summary>
	private readonly Lock gate = new();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the alarm that sounds now, or null.
	/// </summary>
	public ArmedAlarm? Ringing { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Says whether an alarm is past the time it may still ring.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <returns>True when it is.</returns>
	public bool IsTooLate(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		return clock.GetUtcNow() - alarm.NextRingUtc > AlarmBook.LateLimit;
	}

	/// <summary>
	/// Takes the delivery of the alarm itself. Nothing is disarmed or marked as sounded here: the backup stays armed until
	/// <see cref="Sounded"/> or <see cref="FallBack"/> says that the person really got the alarm.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="unknown">What rings when the copy of the alarms is lost or cannot be read.</param>
	/// <returns>The alarm to sound or show, or null when nothing is left to do.</returns>
	public ArmedAlarm? Deliver(int requestCode, Guid stableId, ArmedAlarm unknown) =>
		Take(requestCode, stableId, isBackup: false, unknown);

	/// <summary>
	/// Takes the delivery of the inexact backup. Unlike <see cref="Deliver"/>, it never rings an alarm the book does not
	/// hold, also when the copy of the alarms was lost.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="unknown">What rings when the copy of the alarms cannot be read.</param>
	/// <returns>The alarm to sound or show, or null when nothing is left to do.</returns>
	public ArmedAlarm? DeliverBackup(int requestCode, Guid stableId, ArmedAlarm unknown) =>
		Take(requestCode, stableId, isBackup: true, unknown);

	/// <summary>
	/// Says whether a delivered alarm may sound in the foreground; when it may not, it is shown as a notification.
	/// </summary>
	/// <param name="alarm">The delivered alarm.</param>
	/// <returns>True when the sound has to be started.</returns>
	public bool SoundOrFallBack(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		if (alarm.IsExact && platform.CanRing)
		{
			return true;
		}

		FallBack(alarm);
		return false;
	}

	/// <summary>
	/// Shows an alarm that could not sound in the foreground. It waits for the person, and is missed when the notification
	/// cannot be posted.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	public void FallBack(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		lock (gate)
		{
			Quiet(alarm.RequestCode, alarm.StableId);
			if (!platform.NotifyFallback(alarm))
			{
				registrar.Miss(alarm);
				return;
			}

			// Armed before anything that can fail: whatever sounds now has to have an end.
			var now = clock.GetUtcNow();
			platform.ArmExpiry(alarm, now + AlarmRegistrar.NoticeLimit);
			try
			{
				var noted = book.Change(alarm.RequestCode, alarm.StableId, known => known with { SoundedForUtc = known.NextRingUtc, NotifiedAtUtc = now });
				if (noted is not null)
				{
					platform.DisarmBackup(alarm.RequestCode);
				}
			}
			catch (IOException exception)
			{
				// The backup stays armed and shows it once more.
				LogBookFailed(logger, nameof(FallBack), exception.GetType().Name);
			}
		}
	}

	/// <summary>
	/// Starts to sound an alarm. One that sounds already counts as unanswered.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="unknown">What rings when the copy of the alarms cannot be read.</param>
	/// <returns>The start, or null when the alarm ended, is too late, is not due yet or sounds already.</returns>
	public RingStart? Start(int requestCode, Guid stableId, ArmedAlarm unknown)
	{
		ArgumentNullException.ThrowIfNull(unknown);
		lock (gate)
		{
			if (IsRinging(requestCode, stableId))
			{
				return null;
			}

			var alarm = FindOr(requestCode, stableId, unknown);

			// A start that Android delivers again after a snooze must not ring early and use up a snooze.
			if (alarm is null || IsEarly(alarm))
			{
				return null;
			}

			if (IsTooLate(alarm))
			{
				registrar.Miss(alarm);
				return null;
			}

			var displaced = Ringing is { } current
				? Unanswered(current.RequestCode, current.StableId)
				: new AlarmOutcome(AlarmOutcomeKind.None);
			Ringing = alarm;
			return new RingStart(alarm, displaced);
		}
	}

	/// <summary>
	/// Records that an alarm really sounds, which makes its backup useless.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	public void Sounded(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			try
			{
				book.Change(requestCode, stableId, known => known with { SoundedForUtc = known.NextRingUtc, NotifiedAtUtc = null });
			}
			catch (IOException exception)
			{
				// Without the mark the backup stays, and its delivery is ignored while the alarm sounds.
				LogBookFailed(logger, nameof(Sounded), exception.GetType().Name);
				return;
			}

			platform.DisarmBackup(requestCode);
		}
	}

	/// <summary>
	/// Handles that the time limit of a fallback notification ended. It never makes anything sound again.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="unknown">What is reported when the book cannot be read.</param>
	public void Expire(int requestCode, Guid stableId, ArmedAlarm unknown)
	{
		ArgumentNullException.ThrowIfNull(unknown);
		lock (gate)
		{
			if (IsRinging(requestCode, stableId))
			{
				return;
			}

			ArmedAlarm? alarm;
			try
			{
				alarm = book.Find(requestCode, stableId);
			}
			catch (IOException)
			{
				registrar.Miss(unknown);
				return;
			}

			// Ended meanwhile: only what it left on the phone has to go.
			if (alarm is null)
			{
				platform.ClearNotification(requestCode, stableId);
				return;
			}

			// Without the mark no notification waits: the check is left over from before a snooze or a new ring.
			if (alarm.NotifiedAtUtc is not { } notified)
			{
				return;
			}

			if (clock.GetUtcNow() - notified < AlarmRegistrar.NoticeLimit)
			{
				platform.ArmExpiry(alarm, notified + AlarmRegistrar.NoticeLimit);
				return;
			}

			registrar.Miss(alarm);
		}
	}

	/// <summary>
	/// Handles that the notification of an alarm left the phone without the Dismiss button: the person swiped it away, or,
	/// after the time limit, the phone removed it, which counts as missed.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>What happened.</returns>
	public AlarmOutcome Swiped(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			var alarm = FindOr(requestCode, stableId, null);
			return alarm?.NotifiedAtUtc is { } notified && clock.GetUtcNow() - notified >= AlarmRegistrar.NoticeLimit
				? Miss(alarm)
				: Dismiss(requestCode, stableId);
		}
	}

	/// <summary>
	/// Finds the alarm the ringing screen of a notification shows. The notification can open the screen before it was noted
	/// in the book, so every due alarm that has not ended counts.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="unknown">What is shown when the book cannot be read.</param>
	/// <returns>The alarm, or null when it ended.</returns>
	public ArmedAlarm? FindShown(int requestCode, Guid stableId, ArmedAlarm unknown)
	{
		var alarm = FindOr(requestCode, stableId, unknown);
		return alarm is null || IsEarly(alarm) ? null : alarm;
	}

	/// <summary>
	/// Postpones an alarm. After the last snooze nothing changes.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>What happened.</returns>
	public AlarmOutcome Snooze(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			var snoozed = Postpone(requestCode, stableId);
			if (snoozed is null)
			{
				return new AlarmOutcome(AlarmOutcomeKind.None);
			}

			if (!registrar.ArmOrDelay(snoozed, snoozed.NextRingUtc))
			{
				return Miss(snoozed);
			}

			Quiet(requestCode, stableId);
			return new AlarmOutcome(AlarmOutcomeKind.Snoozed, snoozed);
		}
	}

	/// <summary>
	/// Ends an alarm. A request code that meanwhile holds another occurrence is not touched.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>What happened.</returns>
	public AlarmOutcome Dismiss(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			var sounding = IsRinging(requestCode, stableId) ? Ringing : null;
			platform.ClearNotification(requestCode, stableId);
			Quiet(requestCode, stableId);
			ArmedAlarm? alarm = null;
			try
			{
				alarm = book.End(new DeliveryEvent(DeliveryEventKind.Dismissed, requestCode, stableId));
			}
			catch (IOException exception)
			{
				// Nothing is recorded or cancelled: the alarm may ring once more, which is better than cancelling another.
				LogBookFailed(logger, nameof(Dismiss), exception.GetType().Name);
			}

			if (alarm is not null)
			{
				platform.Disarm(requestCode);
			}

			return (alarm ?? sounding) is { } ended
				? new AlarmOutcome(AlarmOutcomeKind.Dismissed, ended)
				: new AlarmOutcome(AlarmOutcomeKind.None);
		}
	}

	/// <summary>
	/// Handles an alarm nobody answered: it is postponed, and after the last snooze it is missed.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>What happened.</returns>
	public AlarmOutcome Unanswered(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			var alarm = FindOr(requestCode, stableId, IsRinging(requestCode, stableId) ? Ringing : null);
			if (alarm is null)
			{
				return new AlarmOutcome(AlarmOutcomeKind.None);
			}

			return alarm.Snoozes < AlarmBook.MaximumSnoozes ? Snooze(requestCode, stableId) : Miss(alarm);
		}
	}

	/// <summary>
	/// Cancels a range of request codes.
	/// </summary>
	/// <param name="first">The first code, included.</param>
	/// <param name="last">The last code, included.</param>
	/// <returns>True when the sounding alarm was among them, so that its sound has to stop.</returns>
	public bool Cancel(int first, int last)
	{
		lock (gate)
		{
			var isSounding = Ringing is { } current && current.RequestCode >= first && current.RequestCode <= last;
			if (isSounding)
			{
				Ringing = null;
			}

			registrar.Cancel(first, last);
			return isSounding;
		}
	}

	/// <summary>
	/// Handles that whatever sounded is gone: an alarm that nothing ended is missed, never forgotten.
	/// </summary>
	public void Abandon()
	{
		lock (gate)
		{
			if (Ringing is { } current)
			{
				Miss(current);
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Logs a use of the alarm book that failed. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="step">The method that carries on.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The alarm book failed in {Step} with {Kind}")]
	private static partial void LogBookFailed(ILogger logger, string step, string kind);

	/// <summary>
	/// Decides what a delivery with a readable book means.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="isBackup">Whether the inexact backup brought it.</param>
	/// <param name="unknown">What rings when the copy of the alarms was lost.</param>
	/// <returns>The alarm to sound or show, or null.</returns>
	private ArmedAlarm? Accept(int requestCode, Guid stableId, bool isBackup, ArmedAlarm unknown)
	{
		var alarm = book.Find(requestCode, stableId);
		if (alarm is null)
		{
			if (isBackup || !book.IsDamaged)
			{
				platform.ClearNotification(requestCode, stableId);
				return null;
			}

			alarm = book.Put(unknown);
		}

		if (alarm.NotifiedAtUtc is { } notified)
		{
			if (clock.GetUtcNow() - notified >= AlarmRegistrar.NoticeLimit)
			{
				registrar.Miss(alarm);
			}

			return null;
		}

		if (alarm.SoundedForUtc == alarm.NextRingUtc)
		{
			return null;
		}

		if (IsTooLate(alarm))
		{
			registrar.Miss(alarm);
			return null;
		}

		book.Hold(new DeliveryEvent(DeliveryEventKind.Delivered, requestCode, stableId));
		return alarm;
	}

	/// <summary>
	/// Handles a delivery, also with a book that cannot be read.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="isBackup">Whether the inexact backup brought it.</param>
	/// <param name="unknown">What rings when the copy of the alarms is lost or cannot be read.</param>
	/// <returns>The alarm to sound or show, or null.</returns>
	private ArmedAlarm? Take(int requestCode, Guid stableId, bool isBackup, ArmedAlarm unknown)
	{
		ArgumentNullException.ThrowIfNull(unknown);
		lock (gate)
		{
			if (IsRinging(requestCode, stableId))
			{
				return null;
			}

			try
			{
				return Accept(requestCode, stableId, isBackup, unknown);
			}
			catch (IOException)
			{
				// Better a neutral alarm than none.
				return unknown;
			}
		}
	}

	/// <summary>
	/// Reads an alarm, or gives a stand-in when the book cannot be read.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="whenUnreadable">The stand-in.</param>
	/// <returns>The alarm, the stand-in, or null.</returns>
	private ArmedAlarm? FindOr(int requestCode, Guid stableId, ArmedAlarm? whenUnreadable)
	{
		try
		{
			return book.Find(requestCode, stableId);
		}
		catch (IOException)
		{
			return whenUnreadable;
		}
	}

	/// <summary>
	/// Postpones in the book, or only in memory when the book cannot be written.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>The postponed alarm, or null when it cannot be postponed.</returns>
	private ArmedAlarm? Postpone(int requestCode, Guid stableId)
	{
		var now = clock.GetUtcNow();
		try
		{
			return book.Snooze(requestCode, stableId, now);
		}
		catch (IOException)
		{
			return IsRinging(requestCode, stableId) && Ringing is { Snoozes: < AlarmBook.MaximumSnoozes } current
				? current with { Snoozes = current.Snoozes + 1, SnoozedUntilUtc = now + AlarmBook.SnoozeLength }
				: null;
		}
	}

	/// <summary>
	/// Says whether the time of an alarm has not come yet.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <returns>True when it has not.</returns>
	private bool IsEarly(ArmedAlarm alarm) => alarm.NextRingUtc - clock.GetUtcNow() > EarlyTolerance;

	/// <summary>
	/// Says whether this alarm is the one that sounds.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>True when it is.</returns>
	private bool IsRinging(int requestCode, Guid stableId) => Ringing?.RequestCode == requestCode && Ringing.StableId == stableId;

	/// <summary>
	/// Forgets the sounding alarm when it is this one.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	private void Quiet(int requestCode, Guid stableId)
	{
		if (IsRinging(requestCode, stableId))
		{
			Ringing = null;
		}
	}

	/// <summary>
	/// Ends an alarm that got no answer.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <returns>What happened.</returns>
	private AlarmOutcome Miss(ArmedAlarm alarm)
	{
		registrar.Miss(alarm);
		Quiet(alarm.RequestCode, alarm.StableId);
		return new AlarmOutcome(AlarmOutcomeKind.Missed, alarm);
	}
	#endregion
}
