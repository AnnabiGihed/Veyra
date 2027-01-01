namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Arms and cancels alarms in Android's alarm manager. A wake alarm is an alarm clock; its backup and late
///               alarms are inexact, which Android keeps when the exact alarm permission is taken away.
/// </summary>
public sealed class AndroidAlarmPlatform : IAlarmPlatform
{
	#region Properties
	/// <inheritdoc />
	public bool CanRing => AndroidDevicePermissions.CanScheduleExactAlarms(Android.App.Application.Context);
	#endregion

	#region IAlarmPlatform Implementation
	/// <inheritdoc />
	public bool Arm(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		if (alarm.IsExact && !AndroidDevicePermissions.CanScheduleExactAlarms(Android.App.Application.Context))
		{
			return false;
		}

		return Schedule(alarm, atUtc, AlarmIntents.Ring, alarm.IsExact);
	}

	/// <inheritdoc />
	public bool ArmBackup(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		return Schedule(alarm, atUtc, AlarmIntents.Backup, isExact: false);
	}

	/// <inheritdoc />
	public void Disarm(int requestCode)
	{
		Cancel(requestCode, AlarmIntents.Ring);
		Cancel(requestCode, AlarmIntents.Backup);
	}

	/// <inheritdoc />
	public void DisarmBackup(int requestCode) => Cancel(requestCode, AlarmIntents.Backup);

	/// <inheritdoc />
	public bool NotifyFallback(ArmedAlarm alarm) => AlarmNotifications.Fallback(Android.App.Application.Context, alarm);

	/// <inheritdoc />
	public bool ArmExpiry(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		var context = Android.App.Application.Context;
		if (context.GetSystemService(Context.AlarmService) is not AlarmManager manager)
		{
			return false;
		}

		var intent = AlarmIntents.ForOccurrence(context, typeof(AlarmReceiver), AlarmIntents.Expiry, alarm.RequestCode, alarm.StableId);
		var pending = PendingIntent.GetBroadcast(context, alarm.RequestCode, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!; // Null only with NoCreate.
		try
		{
			manager.SetAndAllowWhileIdle(AlarmType.RtcWakeup, atUtc.ToUnixTimeMilliseconds(), pending);
			return true;
		}
		catch (Java.Lang.IllegalStateException)
		{
			// Android limits how many alarms one app may hold; the notification still times out by itself.
			return false;
		}
	}

	/// <inheritdoc />
	public void ClearNotification(int requestCode, Guid stableId) =>
		NotificationCenter.Cancel(Android.App.Application.Context, requestCode, AlarmIntents.TagFor(stableId));

	/// <inheritdoc />
	public void ClearNotifications(int first, int last)
	{
		foreach (var shown in Shown().Where(item => item.Id >= first && item.Id <= last))
		{
			NotificationCenter.Cancel(Android.App.Application.Context, shown.Id, shown.Tag!); // Filtered on its tag.
		}
	}

	/// <inheritdoc />
	public bool HasNotification(int requestCode, Guid stableId) =>
		Shown().Any(item => item.Id == requestCode && string.Equals(item.Tag, AlarmIntents.TagFor(stableId), StringComparison.Ordinal));

	/// <inheritdoc />
	public bool NotifyMissed(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		var texts = HostServices.Texts();
		var culture = HostServices.Get<Veyra.ViewModels.Localization.ILocalizer>().Culture;
		var body = string.Format(culture, texts.Missed, alarm.WakeLocal.ToString("t", culture));
		return AlarmNotifications.Missed(Android.App.Application.Context, alarm.StableId, texts.MissedTitle, body);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lists the alarm notifications that are on the phone.
	/// </summary>
	/// <returns>The notifications whose tag belongs to an alarm; none when Android does not tell, so that an alarm rings
	/// again rather than counting as shown.</returns>
	private static List<Android.Service.Notification.StatusBarNotification> Shown()
	{
		var manager = Android.App.Application.Context.GetSystemService(Context.NotificationService) as NotificationManager;
		try
		{
			return (manager?.GetActiveNotifications() ?? [])
				.Where(item => item.Tag?.StartsWith(AlarmIntents.Tag + ":", StringComparison.Ordinal) == true)
				.ToList();
		}
		catch (Java.Lang.SecurityException exception)
		{
			return Unknown(exception);
		}
		catch (Java.Lang.IllegalStateException exception)
		{
			return Unknown(exception);
		}
	}

	/// <summary>
	/// Logs that the shown notifications cannot be listed.
	/// </summary>
	/// <param name="exception">The failure; only its type is logged.</param>
	/// <returns>An empty list.</returns>
	private static List<Android.Service.Notification.StatusBarNotification> Unknown(Java.Lang.Exception exception)
	{
		Android.Util.Log.Warn(AlarmIntents.Tag, $"Shown notifications cannot be listed: {exception.GetType().Name}.");
		return [];
	}

	/// <summary>
	/// Sets one alarm in the alarm manager.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When it fires.</param>
	/// <param name="action">The alarm or its backup.</param>
	/// <param name="isExact">Whether it is an alarm clock.</param>
	/// <returns>True when Android accepted it.</returns>
	private static bool Schedule(ArmedAlarm alarm, DateTimeOffset atUtc, string action, bool isExact)
	{
		var context = Android.App.Application.Context;
		if (context.GetSystemService(Context.AlarmService) is not AlarmManager manager)
		{
			return false;
		}

		var pending = AlarmIntents.Pending(context, alarm.RequestCode, alarm.StableId, PendingIntentFlags.UpdateCurrent, action)!; // Null only with NoCreate.
		var at = atUtc.ToUnixTimeMilliseconds();
		try
		{
			if (isExact)
			{
				using var clock = new AlarmManager.AlarmClockInfo(at, NotificationCenter.OpenApp(context));
				manager.SetAlarmClock(clock, pending);
			}
			else
			{
				manager.SetAndAllowWhileIdle(AlarmType.RtcWakeup, at, pending);
			}

			return true;
		}
		catch (Java.Lang.SecurityException)
		{
			// The permission went away between the check and the call.
			return false;
		}
		catch (Java.Lang.IllegalStateException)
		{
			// Android limits how many alarms one app may hold.
			return false;
		}
	}

	/// <summary>
	/// Cancels one pending alarm when there is one.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="action">The alarm or its backup.</param>
	private static void Cancel(int requestCode, string action)
	{
		var context = Android.App.Application.Context;
		var existing = AlarmIntents.Pending(context, requestCode, Guid.Empty, PendingIntentFlags.NoCreate, action);
		if (existing is not null)
		{
			(context.GetSystemService(Context.AlarmService) as AlarmManager)?.Cancel(existing);
			existing.Cancel();
		}
	}
	#endregion
}
