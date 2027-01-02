namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.Content;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Receives an alarm when its time comes: starts the ringing service or posts the fallback notification, then
///               records the delivery.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false, DirectBootAware = true)]
public sealed class AlarmReceiver : BroadcastReceiver
{
	#region Static Instances
	/// <summary>
	/// How long taking the person's language may delay the sound. Android lets an app start the ringing service for only
	/// about ten seconds after the alarm, and starting the app has to fit in as well.
	/// </summary>
	private static readonly TimeSpan LanguageLimit = TimeSpan.FromSeconds(1);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override void OnReceive(Context? context, Intent? intent)
	{
		if (context is null || AlarmIntents.Read(intent) is not { } target)
		{
			return;
		}

		var (requestCode, stableId) = target;
		var ringer = HostServices.Get<AlarmRinger>();
		switch (intent?.Action)
		{
			case AlarmIntents.Dismiss:
				End(context, ringer, stableId, () => ringer.Dismiss(requestCode, stableId));
				break;
			case AlarmIntents.Swiped:
				End(context, ringer, stableId, () => ringer.Swiped(requestCode, stableId));
				break;
			case AlarmIntents.Expiry:
				End(context, ringer, stableId, () => ringer.Expire(requestCode, stableId, Unknown(requestCode, stableId)));
				break;
			default:
				var isBackup = string.Equals(intent?.Action, AlarmIntents.Backup, StringComparison.Ordinal);
				HostServices.Continue(this, async _ => await RingAsync(context, requestCode, stableId, isBackup).ConfigureAwait(false));
				break;
		}
	}
	#endregion

	#region Internal Methods
	/// <summary>
	/// Stands in for an alarm the book lost or cannot give, because a pending alarm that fires is still wanted.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>An exact alarm due now, titled and worded with the name of the alarm channel.</returns>
	internal static ArmedAlarm Unknown(int requestCode, Guid stableId)
	{
		var now = TimeProvider.System.GetUtcNow();
		var title = HostServices.Texts().AlarmChannel;
		return new ArmedAlarm(requestCode, stableId, now, TimeOnly.FromDateTime(DateTime.Now), TimeZoneInfo.Local.Id, IsExact: true, title, title);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records the delivery and lets the alarm sound, or shows it when it cannot.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="isBackup">Whether the inexact backup brought it.</param>
	/// <returns>A task that completes when the alarm was handed on.</returns>
	private static async Task RingAsync(Context context, int requestCode, Guid stableId, bool isBackup)
	{
		var ringer = HostServices.Get<AlarmRinger>();

		// Kept first, so that a synchronization running now sees a ringing alarm and leaves it alone.
		var unknown = Unknown(requestCode, stableId);
		var alarm = isBackup
			? ringer.DeliverBackup(requestCode, stableId, unknown)
			: ringer.Deliver(requestCode, stableId, unknown);
		if (alarm is not null)
		{
			await PrepareAsync(context).ConfigureAwait(false);
			if (ringer.SoundOrFallBack(alarm) && !TryStartRinging(context, requestCode, stableId))
			{
				ringer.FallBack(alarm);
			}
		}

		// Recorded only now, so that it cannot delay the sound. A delivery can also end an alarm as missed.
		await HostServices.Get<AlarmJournal>().FlushAsync(CancellationToken.None).ConfigureAwait(false);
	}

	/// <summary>
	/// Takes the person's language, without ever delaying the sound for long.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>A task that completes when the alarm can sound.</returns>
	private static async Task PrepareAsync(Context context)
	{
		if (!DeviceEventReceiver.IsUnlocked(context))
		{
			return;
		}

		using var limit = new CancellationTokenSource(LanguageLimit);
		try
		{
			await HostServices.Get<DeviceRestore>().ApplyLanguageAsync(limit.Token).WaitAsync(LanguageLimit, CancellationToken.None).ConfigureAwait(false);
		}

		// Nothing may keep the alarm from sounding.
		catch (Exception exception) when (exception is not OutOfMemoryException)
		{
			Android.Util.Log.Warn(AlarmIntents.Tag, $"Alarm preparation failed with {exception.GetType().Name}.");
		}
	}

	/// <summary>
	/// Starts the ringing service.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>False when Android refused the start.</returns>
	private static bool TryStartRinging(Context context, int requestCode, Guid stableId)
	{
		try
		{
			ContextCompat.StartForegroundService(context, AlarmIntents.For(context, typeof(AlarmRingService), AlarmIntents.Ring, requestCode, stableId));
			return true;
		}
		catch (Java.Lang.IllegalStateException)
		{
			return false;
		}
		catch (Java.Lang.SecurityException)
		{
			return false;
		}
	}

	/// <summary>
	/// Ends an alarm from its notification or its time limit, stops the service when it sounded it, lets the ringing screen
	/// follow and has it recorded.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="ringer">Knows what sounds.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="end">Ends the alarm.</param>
	private void End(Context context, AlarmRinger ringer, Guid stableId, Action end)
	{
		var wasSounding = ringer.Ringing?.StableId == stableId;
		end();
		if (wasSounding && ringer.Ringing is null)
		{
			AlarmRingService.RequestStop(context);
		}

		AlarmRingService.NotifyChanged();
		HostServices.Continue(this, HostServices.Get<AlarmJournal>().FlushAsync);
	}
	#endregion
}
