namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the notifications of an alarm: ringing, postponed and the fallback without a ringing screen.
/// </summary>
public static class AlarmNotifications
{
	#region Constants
	/// <summary>
	/// The tag of the notice that alarms may not wake the person.
	/// </summary>
	private const string ExactTag = "exact";
	#endregion

	#region Static Instances
	/// <summary>
	/// How long after its time limit a fallback notification removes itself.
	/// </summary>
	private static readonly TimeSpan TimeoutMargin = TimeSpan.FromMinutes(2);
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the notification of the ringing alarm, which opens the full-screen activity.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="alarm">The alarm.</param>
	/// <returns>An ongoing notification with Dismiss and, while a snooze is left, Snooze; both go to the service.</returns>
	public static Notification Ringing(Context context, ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		var texts = HostServices.Texts();
		var open = PendingIntent.GetActivity(context, alarm.RequestCode, Screen(context, alarm), PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
		var builder = Build(context, NotificationCenter.AlarmChannel, alarm);
		builder.SetOngoing(true);
		builder.SetContentIntent(open);
		builder.SetFullScreenIntent(open, true);
		builder.SetForegroundServiceBehavior(NotificationCompat.ForegroundServiceImmediate);

		// Android fills the notification with the colour only for a foreground service, as this one is.
		builder.SetColorized(true);
		if (alarm.Snoozes < AlarmBook.MaximumSnoozes)
		{
			builder.AddAction(0, texts.Snooze, ToService(context, AlarmIntents.Snooze, alarm));
		}

		builder.AddAction(0, texts.Dismiss, ToService(context, AlarmIntents.Dismiss, alarm));
		return builder.Build()!; // The builder always builds.
	}

	/// <summary>
	/// Makes the start of the ringing screen.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="alarm">The alarm that sounds.</param>
	/// <returns>An intent that opens <see cref="AlarmRingActivity"/> for the alarm in its own task.</returns>
	public static Intent Screen(Context context, ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		var screen = AlarmIntents.For(context, typeof(AlarmRingActivity), AlarmIntents.Ring, alarm.RequestCode, alarm.StableId);
		screen.AddFlags(ActivityFlags.NewTask | ActivityFlags.NoUserAction);
		return screen;
	}

	/// <summary>
	/// Shows that a postponed alarm is waiting, with the button that stops it.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="alarm">The alarm.</param>
	public static void Snoozed(Context context, ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		var texts = HostServices.Texts();
		var until = TimeZoneInfo.ConvertTime(alarm.NextRingUtc, TimeZoneInfo.Local);
		var builder = Build(context, NotificationCenter.NoticeChannel, alarm);

		// The app's language, not the phone's, so that the time is written like the rest of the alarm.
		var culture = HostServices.Get<Veyra.ViewModels.Localization.ILocalizer>().Culture;
		builder.SetContentText(string.Format(culture, texts.Snoozed, TimeOnly.FromDateTime(until.DateTime)));
		builder.SetContentIntent(NotificationCenter.OpenApp(context));
		builder.AddAction(0, texts.Dismiss, ToReceiver(context, AlarmIntents.Dismiss, alarm));
		NotificationCenter.Post(context, alarm.RequestCode, AlarmIntents.TagFor(alarm.StableId), builder);
	}

	/// <summary>
	/// Says that the alarms could not be read and will be restored once the app can reach its data.
	/// </summary>
	/// <param name="context">The context.</param>
	public static void RestoreNeeded(Context context)
	{
		var texts = HostServices.Texts();
		var builder = NotificationCenter.Create(context, NotificationCenter.NoticeChannel);
		builder.SetContentTitle(texts.NoticeChannel);
		builder.SetContentText(texts.RestoreNeeded);
		builder.SetContentIntent(NotificationCenter.OpenApp(context));
		builder.SetAutoCancel(true);
		NotificationCenter.Post(context, AlarmIntents.TestCode, "restore", builder);
	}

	/// <summary>
	/// Shows the alarm as a notification that keeps sounding until the person reacts, when it cannot ring in the
	/// foreground. It opens the ringing screen where Android allows that, dismissing or swiping it away ends the alarm, and
	/// it removes itself shortly after the time limit of <see cref="AlarmRegistrar.NoticeLimit"/>.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="alarm">The alarm.</param>
	/// <returns>True when the notification could be posted.</returns>
	public static bool Fallback(Context context, ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);

		// Made first: the channel has to exist before it can be asked whether it may be used.
		var builder = Build(context, NotificationCenter.FallbackChannel, alarm);
		if (!NotificationCenter.CanPost(context, NotificationCenter.FallbackChannel))
		{
			return false;
		}

		var screen = AlarmIntents.ForOccurrence(context, typeof(AlarmRingActivity), AlarmIntents.Ring, alarm.RequestCode, alarm.StableId);
		screen.AddFlags(ActivityFlags.NewTask | ActivityFlags.NoUserAction);
		var open = PendingIntent.GetActivity(context, alarm.RequestCode, screen, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
		builder.SetContentIntent(open);
		builder.SetFullScreenIntent(open, true);
		builder.SetOngoing(true);
		builder.SetDeleteIntent(ToReceiver(context, AlarmIntents.Swiped, alarm));
		builder.AddAction(0, HostServices.Texts().Dismiss, ToReceiver(context, AlarmIntents.Dismiss, alarm));

		// The end of the sound that needs nothing of the app. It comes after the time limit, so that it reads as missed.
		builder.SetTimeoutAfter((long)(AlarmRegistrar.NoticeLimit + TimeoutMargin).TotalMilliseconds);
		builder.SetSound(Android.Media.RingtoneManager.GetDefaultUri(Android.Media.RingtoneType.Alarm), (int)Android.Media.Stream.Alarm);
		var notification = builder.Build()!; // The builder always builds.
		notification.Flags |= NotificationFlags.Insistent;
		NotificationCenter.Post(context, alarm.RequestCode, AlarmIntents.TagFor(alarm.StableId), notification);
		return true;
	}

	/// <summary>
	/// Tells the person that an alarm got no answer or did not sound.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="stableId">The occurrence, so that it is announced once.</param>
	/// <param name="title">The title.</param>
	/// <param name="body">The text.</param>
	/// <returns>True when the notice could be shown.</returns>
	public static bool Missed(Context context, Guid stableId, string title, string body)
	{
		if (!NotificationCenter.CanPost(context, NotificationCenter.NoticeChannel))
		{
			return false;
		}

		var builder = NotificationCenter.Create(context, NotificationCenter.NoticeChannel);
		builder.SetContentTitle(title);
		builder.SetContentText(body);
		builder.SetContentIntent(NotificationCenter.OpenApp(context));
		builder.SetAutoCancel(true);
		NotificationCenter.Post(context, stableId.GetHashCode(), "missed", builder);
		return true;
	}

	/// <summary>
	/// Warns that Android no longer lets the kept alarms wake the person.
	/// </summary>
	/// <param name="context">The context.</param>
	public static void ExactAlarmsOff(Context context)
	{
		var texts = HostServices.Texts();
		var builder = NotificationCenter.Create(context, NotificationCenter.NoticeChannel);
		builder.SetContentTitle(texts.NoticeChannel);
		builder.SetContentText(texts.ExactAlarmsOff);
		builder.SetContentIntent(NotificationCenter.OpenApp(context));
		builder.SetAutoCancel(true);
		NotificationCenter.Post(context, AlarmIntents.TestCode, ExactTag, builder);
	}

	/// <summary>
	/// Takes back the warning of <see cref="ExactAlarmsOff"/> once Android lets the alarms wake the person again.
	/// </summary>
	/// <param name="context">The context.</param>
	public static void ClearExactAlarmsOff(Context context)
	{
		if (AndroidDevicePermissions.CanScheduleExactAlarms(context))
		{
			NotificationCenter.Cancel(context, AlarmIntents.TestCode, ExactTag);
		}
	}

	/// <summary>
	/// Makes the notification a start needs when there is nothing to ring any more; it disappears with the service.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>A notification of the notice channel that holds only the name of that channel.</returns>
	public static Notification Stopping(Context context)
	{
		var builder = NotificationCenter.Create(context, NotificationCenter.NoticeChannel);
		builder.SetContentTitle(HostServices.Texts().NoticeChannel);
		return builder.Build()!; // The builder always builds.
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts an alarm notification.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="channel">The channel.</param>
	/// <param name="alarm">The alarm.</param>
	/// <returns>A builder with the alarm's words, the alarm category, the highest priority and visible on a locked screen.</returns>
	private static NotificationCompat.Builder Build(Context context, string channel, ArmedAlarm alarm)
	{
		var builder = NotificationCenter.Create(context, channel);
		builder.SetContentTitle(alarm.Title);
		builder.SetContentText(alarm.Body);
		builder.SetCategory(NotificationCompat.CategoryAlarm);
		builder.SetPriority(NotificationCompat.PriorityMax);
		builder.SetVisibility(NotificationCompat.VisibilityPublic);
		builder.SetColor(AndroidX.Core.Content.ContextCompat.GetColor(context, Resource.Color.colorPrimary));
		return builder;
	}

	/// <summary>
	/// Builds an action that works while no alarm service runs.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="action">What the action does.</param>
	/// <param name="alarm">The alarm.</param>
	/// <returns>A broadcast to <see cref="AlarmReceiver"/> for this occurrence; null only when Android gives none.</returns>
	private static PendingIntent? ToReceiver(Context context, string action, ArmedAlarm alarm) =>
		PendingIntent.GetBroadcast(
			context,
			alarm.RequestCode,
			AlarmIntents.ForOccurrence(context, typeof(AlarmReceiver), action, alarm.RequestCode, alarm.StableId),
			PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

	/// <summary>
	/// Builds a button that reaches the running alarm service.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="action">What the button does.</param>
	/// <param name="alarm">The alarm.</param>
	/// <returns>A start command of <see cref="AlarmRingService"/>; null only when Android gives none.</returns>
	private static PendingIntent? ToService(Context context, string action, ArmedAlarm alarm) =>
		PendingIntent.GetService(
			context,
			alarm.RequestCode,
			AlarmIntents.For(context, typeof(AlarmRingService), action, alarm.RequestCode, alarm.StableId),
			PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
	#endregion
}
