namespace Veyra.Mobile.Device;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and requests what Android asks a person to allow for alarms and reminders.
/// </summary>
public sealed class AndroidDevicePermissions : IDevicePermissions
{
	#region Public Methods
	/// <inheritdoc />
	public Task<AlarmPermissions> ReadAsync(CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		return Task.FromResult(new AlarmPermissions(
			CanScheduleExactAlarms(context),
			CanUseFullScreenIntent(context),
			CanPostAlarms(context))
		{
			IsSilenced = IsSilenced(context),
		});
	}

	/// <inheritdoc />
	public async Task<bool> RequestNotificationsAsync(CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
		{
			await ActivityRequests
				.RequestPermissionsAsync([Android.Manifest.Permission.PostNotifications], cancellationToken)
				.ConfigureAwait(false);
		}

		return CanPostAlarms(context);
	}

	/// <inheritdoc />
	public Task OpenExactAlarmSettingsAsync(CancellationToken cancellationToken) => OperatingSystem.IsAndroidVersionAtLeast(31)
		? OpenAsync(new Intent(Settings.ActionRequestScheduleExactAlarm, PackageUri()))
		: OpenAsync(DetailsIntent());

	/// <inheritdoc />
	public Task OpenFullScreenSettingsAsync(CancellationToken cancellationToken) => OperatingSystem.IsAndroidVersionAtLeast(34)
		? OpenAsync(new Intent(Settings.ActionManageAppUseFullScreenIntent, PackageUri()))
		: OpenAsync(DetailsIntent());

	/// <inheritdoc />
	public Task OpenNotificationSettingsAsync(CancellationToken cancellationToken)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			return OpenAsync(DetailsIntent());
		}

		var intent = new Intent(Settings.ActionAppNotificationSettings);
		intent.PutExtra(Settings.ExtraAppPackage, Android.App.Application.Context.PackageName);
		return OpenAsync(intent);
	}

	/// <summary>
	/// Reads whether exact alarms are allowed; before Android 12 they always are.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>Whether setAlarmClock may be used.</returns>
	public static bool CanScheduleExactAlarms(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (!OperatingSystem.IsAndroidVersionAtLeast(31))
		{
			return true;
		}

		return context.GetSystemService(Context.AlarmService) is AlarmManager alarms && alarms.CanScheduleExactAlarms();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Says whether an alarm would be shown, as a ringing alarm and as its fallback.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>False when notifications are off for the app or for one of the two alarm categories.</returns>
	private static bool CanPostAlarms(Context context) =>
		NotificationCenter.CanPost(context, NotificationCenter.AlarmChannel)
		&& NotificationCenter.CanPost(context, NotificationCenter.FallbackChannel);

	/// <summary>
	/// Reads whether a full-screen alarm is allowed; before Android 14 it always is.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>Whether the ring screen may open over the lock screen.</returns>
	private static bool CanUseFullScreenIntent(Context context)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(34))
		{
			return true;
		}

		return context.GetSystemService(Context.NotificationService) is NotificationManager manager && manager.CanUseFullScreenIntent();
	}

	/// <summary>
	/// Names this app for a settings page.
	/// </summary>
	/// <returns>The package address.</returns>
	private static Android.Net.Uri? PackageUri() =>
		Android.Net.Uri.FromParts("package", Android.App.Application.Context.PackageName, null);

	/// <summary>
	/// The general settings page of the app, for versions without a narrower one.
	/// </summary>
	/// <returns>The intent.</returns>
	private static Intent DetailsIntent() => new(Settings.ActionApplicationDetailsSettings, PackageUri());

	/// <summary>
	/// Opens a settings page, from the current activity when there is one.
	/// </summary>
	/// <param name="intent">The page.</param>
	/// <returns>A task that completes when the page was asked to open.</returns>
	private static Task OpenAsync(Intent intent) => MainThread.InvokeOnMainThreadAsync(() =>
	{
		intent.AddFlags(ActivityFlags.NewTask);
		try
		{
			Android.App.Application.Context.StartActivity(intent);
		}
		catch (ActivityNotFoundException)
		{
			// Some phones have no such page; the permission stays reported as missing.
			Android.App.Application.Context.StartActivity(DetailsIntent().AddFlags(ActivityFlags.NewTask));
		}
	});

	/// <summary>
	/// Says whether an alarm would make no sound.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>True when the alarm volume is zero or total silence is on.</returns>
	private static bool IsSilenced(Context context) =>
		(context.GetSystemService(Context.AudioService) is Android.Media.AudioManager audio
			&& audio.GetStreamVolume(Android.Media.Stream.Alarm) == 0)
		|| (context.GetSystemService(Context.NotificationService) is NotificationManager notifications
			&& notifications.CurrentInterruptionFilter == InterruptionFilter.None);
	#endregion
}
