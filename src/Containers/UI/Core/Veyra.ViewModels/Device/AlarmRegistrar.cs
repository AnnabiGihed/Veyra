namespace Veyra.ViewModels.Device;

using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides what to arm when an alarm is registered, armed again after a restart or cancelled, and keeps the
///               <see cref="AlarmBook"/> in step.
/// </summary>
/// <param name="book">The copy readable before the first unlock.</param>
/// <param name="platform">Arms and cancels on the phone.</param>
/// <param name="clock">Tells the current instant.</param>
/// <param name="logger">Records the type of a failure the registrar carries on after.</param>
public sealed partial class AlarmRegistrar(AlarmBook book, IAlarmPlatform platform, TimeProvider clock, ILogger<AlarmRegistrar> logger)
{
	#region Static Instances
	/// <summary>
	/// How long after a restart or a start of the app an overdue alarm rings.
	/// </summary>
	private static readonly TimeSpan Soon = TimeSpan.FromSeconds(5);

	/// <summary>
	/// How long after the wake alarm its inexact backup fires.
	/// </summary>
	public static readonly TimeSpan BackupDelay = TimeSpan.FromMinutes(1);

	/// <summary>
	/// How long a notification that could not sound in the foreground may wait for the person before the alarm is missed.
	/// </summary>
	public static readonly TimeSpan NoticeLimit = TimeSpan.FromMinutes(10);
	#endregion

	#region Public Methods
	/// <summary>
	/// Keeps and arms a registration of the coordinator. An occurrence that already ended is not armed again; one that
	/// sounds now, or whose notification waits for the person, is left alone.
	/// </summary>
	/// <param name="registration">The registration.</param>
	/// <param name="ringingCode">The request code that sounds now, or null.</param>
	/// <returns>True when the phone holds it or needs nothing more for it. False when it could not be kept.</returns>
	public bool Register(AlarmRegistration registration, int? ringingCode)
	{
		ArgumentNullException.ThrowIfNull(registration);
		try
		{
			return KeepAndArm(registration, ringingCode);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			// Without its copy the alarm would be lost at a restart, so it is reported as not registered.
			return false;
		}
	}

	/// <summary>
	/// Arms an alarm and, for a wake alarm, its backup. From now on it counts as not sounded.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When it fires.</param>
	/// <returns>True when the phone accepted the alarm.</returns>
	public bool Arm(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		ForgetSound(alarm);
		var isAccepted = platform.Arm(alarm, atUtc);
		if (!alarm.IsExact)
		{
			platform.DisarmBackup(alarm.RequestCode);
		}
		else if (isAccepted)
		{
			var now = clock.GetUtcNow();
			platform.ArmBackup(alarm, (atUtc > now ? atUtc : now) + BackupDelay);
		}

		return isAccepted;
	}

	/// <summary>
	/// Arms an alarm, or an inexact one when the phone refuses the wake alarm: a late notification is better than silence.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When it fires.</param>
	/// <returns>True when the phone accepted either.</returns>
	public bool ArmOrDelay(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		return Arm(alarm, atUtc) || Arm(alarm with { IsExact = false }, atUtc);
	}

	/// <summary>
	/// Arms every kept alarm again after the phone forgot them; late ones ring at once, and those too late are missed.
	/// </summary>
	/// <param name="ringingCode">The request code that sounds now, or null.</param>
	public void ArmStored(int? ringingCode)
	{
		MissStale(ringingCode);
		try
		{
			foreach (var (alarm, atUtc) in book.DueAfterRestart(clock.GetUtcNow(), Soon))
			{
				if (ringingCode == alarm.RequestCode)
				{
					continue;
				}

				if (alarm.NotifiedAtUtc is { } notified)
				{
					Settle(alarm, notified, atUtc);
				}
				else
				{
					ArmOrDelay(alarm, atUtc);
				}
			}
		}
		catch (IOException exception)
		{
			// The next start or synchronization arms what could not be read now.
			LogBookFailed(logger, nameof(ArmStored), exception.GetType().Name);
		}
	}

	/// <summary>
	/// At a start of the app, rings every due alarm that nothing ever sounded or showed, and misses those too late.
	/// </summary>
	/// <param name="ringingCode">The request code that sounds now, or null.</param>
	public void RecoverSilent(int? ringingCode)
	{
		MissStale(ringingCode);
		var now = clock.GetUtcNow();
		try
		{
			foreach (var alarm in book.All().Where(alarm => alarm.NextRingUtc <= now && alarm.RequestCode != ringingCode))
			{
				if (alarm.NotifiedAtUtc is { } notified)
				{
					Settle(alarm, notified, now + Soon);
				}
				else if (alarm.SoundedForUtc != alarm.NextRingUtc)
				{
					ArmOrDelay(alarm, now + Soon);
				}
			}
		}
		catch (IOException exception)
		{
			// The next start or synchronization looks again.
			LogBookFailed(logger, nameof(RecoverSilent), exception.GetType().Name);
		}
	}

	/// <summary>
	/// Ends, as missed, every alarm that is past the late window and that nothing sounds.
	/// </summary>
	/// <param name="ringingCode">The request code that sounds now, or null.</param>
	public void MissStale(int? ringingCode)
	{
		try
		{
			foreach (var alarm in book.TooLate(clock.GetUtcNow()).Where(alarm => alarm.RequestCode != ringingCode))
			{
				Miss(alarm);
			}
		}
		catch (IOException exception)
		{
			// The alarms stay and are looked at again at the next start.
			LogBookFailed(logger, nameof(MissStale), exception.GetType().Name);
		}
	}

	/// <summary>
	/// Ends an alarm nobody answered and tells the person. The alarm of its request code is only cancelled when the book
	/// says that the code holds this occurrence.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	public void Miss(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		if (Holds(alarm.RequestCode, alarm.StableId))
		{
			platform.Disarm(alarm.RequestCode);
		}

		platform.ClearNotification(alarm.RequestCode, alarm.StableId);
		var isNotified = platform.NotifyMissed(alarm);
		try
		{
			book.End(new DeliveryEvent(DeliveryEventKind.Missed, alarm.RequestCode, alarm.StableId, IsNotified: isNotified));
		}
		catch (IOException exception)
		{
			// The person was told; the coordinator finds the alarm missed by its own record.
			LogBookFailed(logger, nameof(Miss), exception.GetType().Name);
		}
	}

	/// <summary>
	/// Says whether a request code certainly belongs to an occurrence, so that cancelling it cannot hit another alarm.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>False also when the book cannot be read: an extra ring is better than a cancelled alarm.</returns>
	public bool Holds(int requestCode, Guid stableId)
	{
		try
		{
			return book.Find(requestCode, stableId) is not null;
		}
		catch (IOException)
		{
			return false;
		}
	}

	/// <summary>
	/// Cancels and forgets the alarms of a range of request codes.
	/// </summary>
	/// <param name="first">The first code, included.</param>
	/// <param name="last">The last code, included.</param>
	public void Cancel(int first, int last)
	{
		for (var code = first; code <= last; code++)
		{
			platform.Disarm(code);
		}

		platform.ClearNotifications(first, last);
		try
		{
			book.RemoveCodes(first, last);
		}
		catch (IOException) when (first == 0 && last >= AlarmReconciler.MaximumRequestCode)
		{
			// Everything goes, so a book that cannot be read goes as a whole; a reset could otherwise never finish.
			book.Delete();
		}
	}

	/// <summary>
	/// Says whether the person has to be warned that the kept alarms can no longer wake them.
	/// </summary>
	/// <param name="canScheduleExactAlarms">Whether Android allows exact alarms now.</param>
	/// <returns>True when exact alarms are not allowed and an alarm is kept, or the kept alarms cannot be read.</returns>
	public bool HasLostExact(bool canScheduleExactAlarms)
	{
		if (canScheduleExactAlarms)
		{
			return false;
		}

		try
		{
			return book.All().Any(alarm => alarm.NextRingUtc > clock.GetUtcNow());
		}
		catch (IOException)
		{
			return true;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes the kept form of a registration.
	/// </summary>
	/// <param name="registration">The registration.</param>
	/// <returns>The alarm.</returns>
	private static ArmedAlarm Armed(AlarmRegistration registration) => new(
		registration.RequestCode,
		registration.StableId,
		registration.RingAtUtc,
		registration.WakeLocal,
		registration.ZoneId,
		registration.IsExact,
		registration.Title,
		registration.Body)
	{
		SnoozedUntilUtc = registration.SnoozedUntilUtc,
	};

	/// <summary>
	/// Keeps the registration, then arms it when something still has to happen.
	/// </summary>
	/// <param name="registration">The registration.</param>
	/// <param name="ringingCode">The request code that sounds now, or null.</param>
	/// <returns>True when the phone holds it or needs nothing more for it.</returns>
	private bool KeepAndArm(AlarmRegistration registration, int? ringingCode)
	{
		var at = registration.SnoozedUntilUtc ?? registration.RingAtUtc;
		var isDue = at <= clock.GetUtcNow();
		var isSnoozed = registration.SnoozedUntilUtc is not null;
		if ((isDue || isSnoozed) && book.IsDismissalWaiting(registration.StableId))
		{
			return true;
		}

		if (!isDue && !isSnoozed)
		{
			book.Supersede(registration.RequestCode, registration.StableId);
		}

		var stored = book.Put(Armed(registration));
		var isHandled = stored.NotifiedAtUtc is not null || (isDue && ringingCode == registration.RequestCode);
		return isHandled || Arm(stored, stored.NextRingUtc);
	}

	/// <summary>
	/// Looks after an alarm that waits as a notification: past its time limit it is missed, a notification that is still on
	/// the phone only gets its time limit armed again, and one that is gone, as after a restart, is rung again.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="notifiedAtUtc">When the notification was posted.</param>
	/// <param name="atUtc">When to ring when the notification is gone.</param>
	private void Settle(ArmedAlarm alarm, DateTimeOffset notifiedAtUtc, DateTimeOffset atUtc)
	{
		if (clock.GetUtcNow() - notifiedAtUtc >= NoticeLimit)
		{
			Miss(alarm);
			return;
		}

		if (platform.HasNotification(alarm.RequestCode, alarm.StableId))
		{
			platform.ArmExpiry(alarm, notifiedAtUtc + NoticeLimit);
			return;
		}

		book.Change(alarm.RequestCode, alarm.StableId, known => known with { NotifiedAtUtc = null });
		ArmOrDelay(alarm with { NotifiedAtUtc = null }, atUtc);
	}

	/// <summary>
	/// Records that an alarm that is armed again has not sounded yet, so that its backup works.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	private void ForgetSound(ArmedAlarm alarm)
	{
		try
		{
			book.Change(alarm.RequestCode, alarm.StableId, known => known with { SoundedForUtc = null });
		}
		catch (IOException exception)
		{
			// Arming matters more than the mark; an unreadable book is reported by the delivery itself.
			LogBookFailed(logger, nameof(ForgetSound), exception.GetType().Name);
		}
	}

	/// <summary>
	/// Logs a use of the alarm book that failed. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="step">The method that carries on.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The alarm book failed in {Step} with {Kind}")]
	private static partial void LogBookFailed(ILogger logger, string step, string kind);
	#endregion
}
