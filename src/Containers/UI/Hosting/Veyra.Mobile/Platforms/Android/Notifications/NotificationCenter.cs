namespace Veyra.Mobile.Notifications;

using Android.App;
using Android.Content;
using Android.Media;
using AndroidX.Core.App;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates the notification channels, one per category, and posts notifications in them.
/// </summary>
public static class NotificationCenter
{
	#region Constants
	/// <summary>
	/// The channel of the ringing alarm; silent, because the alarm service plays the sound.
	/// </summary>
	public const string AlarmChannel = "veyra.alarm";

	/// <summary>
	/// The channel of an alarm that could only be a notification; it has the alarm sound.
	/// </summary>
	public const string FallbackChannel = "veyra.alarm.fallback";

	/// <summary>
	/// The channel of notices about alarms, such as a missed one.
	/// </summary>
	public const string NoticeChannel = "veyra.alarm.notice";

	/// <summary>
	/// The prefix of the reminder channels.
	/// </summary>
	private const string ReminderPrefix = "veyra.reminder.";
	#endregion

	#region Public Methods
	/// <summary>
	/// Names the channel of a reminder category.
	/// </summary>
	/// <param name="category">The category.</param>
	/// <returns>The channel id.</returns>
	public static string ReminderChannel(ReminderCategory category) => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{ReminderPrefix}{(int)category}");

	/// <summary>
	/// Says whether a notification in a channel would be shown.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="channelId">The channel; one that does not exist yet counts as allowed.</param>
	/// <returns>False when notifications are off for the app or the channel.</returns>
	public static bool CanPost(Context context, string channelId)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (NotificationManagerCompat.From(context) is not { } manager || !manager.AreNotificationsEnabled())
		{
			return false;
		}

		return !OperatingSystem.IsAndroidVersionAtLeast(26)
			|| manager.GetNotificationChannel(channelId) is not { } channel
			|| channel.Importance != NotificationImportance.None;
	}

	/// <summary>
	/// Creates the channel if needed and starts a notification in it.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="channelId">The channel.</param>
	/// <returns>The builder, with the app's icon set.</returns>
	public static NotificationCompat.Builder Create(Context context, string channelId)
	{
		ArgumentNullException.ThrowIfNull(context);
		Ensure(context, channelId);
		var builder = new NotificationCompat.Builder(context, channelId);
		builder.SetSmallIcon(Android.Resource.Drawable.IcLockIdleAlarm);
		return builder;
	}

	/// <summary>
	/// Posts or replaces a notification; does nothing when notifications are off.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="id">The notification id within its tag.</param>
	/// <param name="tag">Separates kinds that share ids.</param>
	/// <param name="builder">The notification.</param>
	public static void Post(Context context, int id, string tag, NotificationCompat.Builder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var manager = NotificationManagerCompat.From(context);
		if (manager is not null && manager.AreNotificationsEnabled())
		{
			manager.Notify(tag, id, builder.Build());
		}
	}

	/// <summary>
	/// Posts or replaces a notification that was already built; does nothing when notifications are off.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="id">The notification id within its tag.</param>
	/// <param name="tag">Separates kinds that share ids.</param>
	/// <param name="notification">The notification.</param>
	public static void Post(Context context, int id, string tag, Notification notification)
	{
		ArgumentNullException.ThrowIfNull(notification);
		var manager = NotificationManagerCompat.From(context);
		if (manager is not null && manager.AreNotificationsEnabled())
		{
			manager.Notify(tag, id, notification);
		}
	}

	/// <summary>
	/// Removes a shown notification.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="id">The notification id.</param>
	/// <param name="tag">The tag it was posted with.</param>
	public static void Cancel(Context context, int id, string tag) => NotificationManagerCompat.From(context)?.Cancel(tag, id);

	/// <summary>
	/// Opens the app when a notification is tapped.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>An immutable pending intent that brings <see cref="MainActivity"/> to the front or starts it.</returns>
	public static PendingIntent OpenApp(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var intent = new Intent(context, typeof(MainActivity));
		intent.AddFlags(ActivityFlags.NewTask | ActivityFlags.SingleTop);
		return PendingIntent.GetActivity(context, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!; // Null only with NoCreate.
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a channel with the settings of its kind; an existing channel keeps what the person chose.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="channelId">The channel.</param>
	private static void Ensure(Context context, string channelId)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(26)
			|| context.GetSystemService(Context.NotificationService) is not NotificationManager manager)
		{
			return;
		}

		var isAlarm = channelId is AlarmChannel or FallbackChannel;
		var importance = isAlarm ? NotificationImportance.High : NotificationImportance.Default;
		using var channel = new NotificationChannel(channelId, ChannelName(channelId), importance);
		if (string.Equals(channelId, AlarmChannel, StringComparison.Ordinal))
		{
			channel.SetSound(null, null);
		}
		else if (string.Equals(channelId, FallbackChannel, StringComparison.Ordinal))
		{
			using var attributes = new AudioAttributes.Builder();
			attributes.SetUsage(AudioUsageKind.Alarm);
			channel.SetSound(RingtoneManager.GetDefaultUri(RingtoneType.Alarm), attributes.Build());
			channel.EnableVibration(true);
		}

		manager.CreateNotificationChannel(channel);
	}

	/// <summary>
	/// Names a channel in the person's language.
	/// </summary>
	/// <param name="channelId">The channel.</param>
	/// <returns>The name shown in the system settings.</returns>
	private static string ChannelName(string channelId)
	{
		var texts = HostServices.Texts();
		return channelId switch
		{
			AlarmChannel => texts.AlarmChannel,
			FallbackChannel => texts.FallbackChannel,
			NoticeChannel => texts.NoticeChannel,
			_ => HostServices.Get<ILocalizer>().Name((ReminderCategory)int.Parse(channelId.AsSpan(ReminderPrefix.Length), System.Globalization.CultureInfo.InvariantCulture)),
		};
	}
	#endregion
}
