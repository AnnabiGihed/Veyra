namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Media;
using Android.OS;
using Android.Runtime;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Rings one alarm in the foreground with a rising volume until it is dismissed or postponed, also when the app
///               was closed. The type is systemExempted, which Android provides for apps holding the exact alarm permission
///               that continue an alarm in a service; without it the start is still honoured with a short service.
/// </summary>
[Service(Exported = false, DirectBootAware = true, ForegroundServiceType = ForegroundService.TypeSystemExempted | ForegroundService.TypeShortService)]
public sealed class AlarmRingService : Service
{
	#region Constants
	/// <summary>
	/// The id of the ringing notification.
	/// </summary>
	private const int NotificationId = 9_000;

	/// <summary>
	/// How often the volume rises, in milliseconds.
	/// </summary>
	private const long RampStepMillis = 1_000;
	#endregion

	#region Static Instances
	/// <summary>
	/// An alarm nobody answers postpones itself after this.
	/// </summary>
	private static readonly TimeSpan RingLimit = TimeSpan.FromMinutes(10);

	/// <summary>
	/// The vibration: pause, buzz, pause, in milliseconds.
	/// </summary>
	private static readonly long[] Pattern = [0, 800, 800];
	#endregion

	#region Fields
	/// <summary>
	/// Whether an instance of the service exists, so that nothing starts it only to stop it.
	/// </summary>
	private static volatile bool isRunning;

	/// <summary>
	/// Keeps the processor awake while ringing.
	/// </summary>
	private PowerManager.WakeLock? wakeLock;

	/// <summary>
	/// Plays the sound.
	/// </summary>
	private MediaPlayer? player;

	/// <summary>
	/// Vibrates.
	/// </summary>
	private Vibrator? vibrator;

	/// <summary>
	/// Runs the volume steps on the main thread.
	/// </summary>
	private Handler? handler;

	/// <summary>
	/// When it started.
	/// </summary>
	private long startedAt;

	/// <summary>
	/// The newest start command, so that stopping never drops a start that is still on its way.
	/// </summary>
	private int latestStartId;
	#endregion

	#region Events
	/// <summary>
	/// Raised when the alarm that sounds changes or stops, so that the ringing screen follows.
	/// </summary>
	public static event EventHandler? Changed;
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells the ringing screen that an alarm ended outside the service.
	/// </summary>
	public static void NotifyChanged() => Changed?.Invoke(null, EventArgs.Empty);

	/// <summary>
	/// Tells a running service that the alarm it sounded ended elsewhere. It is a start command and not a stop of the
	/// service, because Android ends the app when a service is stopped while another alarm waits to be delivered to it.
	/// </summary>
	/// <param name="context">The context.</param>
	public static void RequestStop(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);

		// Nothing sounds without a service, and a start still on its way finds its alarm ended and stops by itself.
		if (!isRunning)
		{
			return;
		}

		try
		{
			context.StartService(new Intent(context, typeof(AlarmRingService)).SetAction(AlarmIntents.Stop));
		}
		catch (Java.Lang.IllegalStateException)
		{
			// The service was destroyed meanwhile and Android refuses a start from the background: it is silent already.
		}
	}

	/// <inheritdoc />
	public override void OnCreate()
	{
		base.OnCreate();
		MarkRunning(isAlive: true);
	}

	/// <inheritdoc />
	public override IBinder? OnBind(Intent? intent) => null;

	/// <inheritdoc />
	public override StartCommandResult OnStartCommand(Intent? intent, [GeneratedEnum] StartCommandFlags flags, int startId)
	{
		latestStartId = startId;
		var ringer = HostServices.Get<AlarmRinger>();
		if (AlarmIntents.Read(intent) is { } target)
		{
			switch (intent?.Action)
			{
				case AlarmIntents.Snooze:
					Show(ringer.Snooze(target.RequestCode, target.StableId));
					break;
				case AlarmIntents.Dismiss:
					Show(ringer.Dismiss(target.RequestCode, target.StableId));
					break;
				default:
					Ring(ringer, target.RequestCode, target.StableId);
					break;
			}
		}

		Changed?.Invoke(null, EventArgs.Empty);
		if (ringer.Ringing is null)
		{
			// Silent at once, also when a newer start keeps the service alive.
			Silence();
			StopSelf(startId);
			return StartCommandResult.NotSticky;
		}

		// A killed service is started again with the same alarm. A stop request carries none, so it is not kept.
		return string.Equals(intent?.Action, AlarmIntents.Stop, StringComparison.Ordinal)
			? StartCommandResult.NotSticky
			: StartCommandResult.RedeliverIntent;
	}

	/// <inheritdoc />
	public override void OnDestroy()
	{
		MarkRunning(isAlive: false);
		Silence();

		// Whatever still rings here was ended by nobody, so it is missed. A cancelled alarm is already forgotten.
		HostServices.Get<AlarmRinger>().Abandon();
		HostServices.Forget(HostServices.Get<AlarmJournal>().FlushAsync);
		if (wakeLock is { IsHeld: true })
		{
			wakeLock.Release();
		}

		wakeLock = null;
		Changed?.Invoke(null, EventArgs.Empty);
		base.OnDestroy();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records for <see cref="RequestStop"/> whether an instance of the service exists.
	/// </summary>
	/// <param name="isAlive">Whether one does.</param>
	private static void MarkRunning(bool isAlive) => isRunning = isAlive;

	/// <summary>
	/// Sounds an alarm. Every path enters the foreground, because Android ends an app that promised to and did not.
	/// </summary>
	/// <param name="ringer">Decides what sounds.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	private void Ring(AlarmRinger ringer, int requestCode, Guid stableId)
	{
		if (ringer.Start(requestCode, stableId, AlarmReceiver.Unknown(requestCode, stableId)) is not { } start)
		{
			EnterForeground(ringer.Ringing is { } sounding ? AlarmNotifications.Ringing(this, sounding) : AlarmNotifications.Stopping(this));

			// The alarm may just have been ended as missed.
			HostServices.Forget(HostServices.Get<AlarmJournal>().FlushAsync);
			return;
		}

		Show(start.Displaced);
		NotificationCenter.Cancel(this, requestCode, AlarmIntents.TagFor(stableId));
		if (!EnterForeground(AlarmNotifications.Ringing(this, start.Alarm)))
		{
			ringer.FallBack(start.Alarm);
			HostServices.Forget(HostServices.Get<AlarmJournal>().FlushAsync);
			return;
		}

		KeepAwake();
		Play();
		OpenScreenOverApp(start.Alarm);

		// Only now is the backup useless.
		ringer.Sounded(requestCode, stableId);
	}

	/// <summary>
	/// Opens the ringing screen when the person is looking at the app. Android shows the screen by itself on a locked phone,
	/// but on one in use only a small notification, and it lets an app open a screen only over its own.
	/// </summary>
	/// <param name="alarm">The alarm that sounds.</param>
	private void OpenScreenOverApp(ArmedAlarm alarm)
	{
		using var process = new ActivityManager.RunningAppProcessInfo();
		ActivityManager.GetMyMemoryState(process);
		if (process.Importance != Importance.Foreground)
		{
			return;
		}

		try
		{
			StartActivity(AlarmNotifications.Screen(this, alarm));
		}
		catch (Java.Lang.RuntimeException)
		{
			// The alarm already sounds and its notification has the same buttons; a refused screen must not stop it.
		}
	}

	/// <summary>
	/// Shows what an action led to and has it recorded.
	/// </summary>
	/// <param name="outcome">What happened.</param>
	private void Show(AlarmOutcome outcome)
	{
		if (outcome.Alarm is not { } alarm)
		{
			return;
		}

		NotificationCenter.Cancel(this, alarm.RequestCode, AlarmIntents.TagFor(alarm.StableId));
		if (outcome.Kind == AlarmOutcomeKind.Snoozed)
		{
			AlarmNotifications.Snoozed(this, alarm);
		}

		HostServices.Forget(HostServices.Get<AlarmJournal>().FlushAsync);
	}

	/// <summary>
	/// Enters the foreground with the type chosen from what Android currently allows.
	/// </summary>
	/// <param name="notification">The notification to show.</param>
	/// <returns>True when the service may keep sounding; false when it only honoured the start.</returns>
	private bool EnterForeground(Notification notification)
	{
		if (AndroidDevicePermissions.CanScheduleExactAlarms(this) && TryEnter(notification, isAlarm: true))
		{
			return true;
		}

		TryEnter(notification, isAlarm: false);
		return false;
	}

	/// <summary>
	/// Makes one attempt to enter the foreground, as an alarm or with the type that needs no permission and lasts a few
	/// minutes.
	/// </summary>
	/// <param name="notification">The notification.</param>
	/// <param name="isAlarm">Whether to enter as an alarm.</param>
	/// <returns>True when Android accepted it.</returns>
	private bool TryEnter(Notification notification, bool isAlarm)
	{
		try
		{
			if (!OperatingSystem.IsAndroidVersionAtLeast(34))
			{
				StartForeground(NotificationId, notification);
			}
			else if (isAlarm)
			{
				StartForeground(NotificationId, notification, ForegroundService.TypeSystemExempted);
			}
			else
			{
				StartForeground(NotificationId, notification, ForegroundService.TypeShortService);
			}

			return true;
		}
		catch (Java.Lang.SecurityException)
		{
			return false;
		}
		catch (Java.Lang.IllegalStateException)
		{
			return false;
		}
	}

	/// <summary>
	/// Holds the processor until ringing ends.
	/// </summary>
	private void KeepAwake()
	{
		if (wakeLock is null && GetSystemService(PowerService) is PowerManager power)
		{
			wakeLock = power.NewWakeLock(WakeLockFlags.Partial, "veyra:alarm");
			wakeLock?.SetReferenceCounted(false);
		}

		wakeLock?.Acquire((long)(RingLimit + TimeSpan.FromMinutes(1)).TotalMilliseconds);
	}

	/// <summary>
	/// Starts the sound softly, the vibration and the volume steps.
	/// </summary>
	private void Play()
	{
		Silence();
		startedAt = SystemClock.ElapsedRealtime();
		player = CreatePlayer();
		vibrator = FindVibrator();
		Vibrate();
		handler = new Handler(Looper.MainLooper!); // Every app has a main looper.
		Step();
	}

	/// <summary>
	/// Raises the volume and plans the next step.
	/// </summary>
	private void Step()
	{
		var elapsed = TimeSpan.FromMilliseconds(SystemClock.ElapsedRealtime() - startedAt);
		var ringer = HostServices.Get<AlarmRinger>();
		if (elapsed >= RingLimit && ringer.Ringing is { } unanswered)
		{
			Show(ringer.Unanswered(unanswered.RequestCode, unanswered.StableId));
			Changed?.Invoke(null, EventArgs.Empty);
			Silence();
			StopSelf(latestStartId);
			return;
		}

		var volume = VolumeRamp.At(elapsed);
		player?.SetVolume(volume, volume);
		handler?.PostDelayed(Step, RampStepMillis);
	}

	/// <summary>
	/// Prepares the phone's alarm sound, or its ringtone when that one cannot be read.
	/// </summary>
	/// <returns>The playing sound, or null when none can be played; the phone then only vibrates.</returns>
	private MediaPlayer? CreatePlayer()
	{
		foreach (var type in new[] { RingtoneType.Alarm, RingtoneType.Ringtone, RingtoneType.Notification })
		{
			var sound = RingtoneManager.GetDefaultUri(type);
			if (sound is null)
			{
				continue;
			}

			var candidate = new MediaPlayer();
			try
			{
				using var attributes = new AudioAttributes.Builder();
				attributes.SetUsage(AudioUsageKind.Alarm);
				attributes.SetContentType(AudioContentType.Sonification);
				candidate.SetAudioAttributes(attributes.Build());
				candidate.SetDataSource(this, sound);
				candidate.Looping = true;
				candidate.Prepare();
				var volume = VolumeRamp.At(TimeSpan.Zero);
				candidate.SetVolume(volume, volume);
				candidate.Start();
				return candidate;
			}
			catch (Exception exception) when (exception is Java.IO.IOException or Java.Lang.IllegalStateException or Java.Lang.SecurityException
				or Java.Lang.IllegalArgumentException)
			{
				candidate.Release();
			}
		}

		return null;
	}

	/// <summary>
	/// Finds the vibrator, from Android 12 through the manager of the vibrators.
	/// </summary>
	/// <returns>The default vibrator, or null when Android offers no vibrator service; the phone then only sounds.</returns>
	private Vibrator? FindVibrator()
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(31))
		{
			return (GetSystemService(VibratorManagerService) as VibratorManager)?.DefaultVibrator;
		}

		return GetSystemService(VibratorService) as Vibrator;
	}

	/// <summary>
	/// Repeats the vibration pattern until cancelled.
	/// </summary>
	private void Vibrate()
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
		{
			using var effect = VibrationEffect.CreateWaveform(Pattern, 0);
			using var usage = VibrationAttributes.CreateForUsage((int)VibrationAttributesUsageClass.Alarm);
			vibrator?.Vibrate(effect!, usage); // The factory returns a value for this constant pattern.
		}
		else if (OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			using var effect = VibrationEffect.CreateWaveform(Pattern, 0);
			using var attributes = new AudioAttributes.Builder();
			attributes.SetUsage(AudioUsageKind.Alarm);
			vibrator?.Vibrate(effect, attributes.Build());
		}
		else
		{
			vibrator?.Vibrate(Pattern, 0);
		}
	}

	/// <summary>
	/// Stops sound, vibration and steps.
	/// </summary>
	private void Silence()
	{
		handler?.RemoveCallbacksAndMessages(null);
		handler = null;
		player?.Stop();
		player?.Release();
		player = null;
		vibrator?.Cancel();
	}
	#endregion
}
