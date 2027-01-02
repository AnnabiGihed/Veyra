namespace Veyra.Mobile.Alarms;

using Android.Animation;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using AndroidX.Core.Content;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the ringing screen over the lock screen. It is a native layout, so that an alarm never depends on the web
///               view.
/// </summary>
[Activity(Theme = "@style/AlarmRing", Exported = false, DirectBootAware = true, ExcludeFromRecents = true, TaskAffinity = "", LaunchMode = LaunchMode.SingleInstance)]
public sealed class AlarmRingActivity : Activity
{
	#region Constants
	/// <summary>
	/// The largest size of the clock, in device-independent pixels.
	/// </summary>
	private const float LargestClock = 96f;

	/// <summary>
	/// The smallest size of the clock, which a long time such as "10:30 PM" needs on a narrow phone.
	/// </summary>
	private const float SmallestClock = 40f;

	/// <summary>
	/// The space the layout keeps beside the clock, both sides together, in device-independent pixels.
	/// </summary>
	private const float ClockMargin = 48f;

	/// <summary>
	/// How much the sun grows while it pulses.
	/// </summary>
	private const float PulseScale = 1.12f;

	/// <summary>
	/// How long the sun takes to grow or shrink, in milliseconds.
	/// </summary>
	private const long PulseMillis = 1_400;
	#endregion

	#region Fields
	/// <summary>
	/// Closes the screen of a waiting notification after its time limit.
	/// </summary>
	private Handler? closing;

	/// <summary>
	/// Lets the sun pulse while an alarm sounds.
	/// </summary>
	private ObjectAnimator? pulse;

	/// <summary>
	/// The occurrence this screen already tried to let ring, so that a refused try is not repeated without end.
	/// </summary>
	private Guid? triedToRing;
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		ShowOverLockScreen();
		AlarmRingService.Changed += OnChanged;
		Draw();
	}

	/// <inheritdoc />
	protected override void OnResume()
	{
		base.OnResume();
		TakeOverFromNotification();
	}

	/// <inheritdoc />
	protected override void OnNewIntent(Intent? intent)
	{
		base.OnNewIntent(intent);
		Intent = intent;
		Draw();
	}

	/// <inheritdoc />
	protected override void OnDestroy()
	{
		AlarmRingService.Changed -= OnChanged;
		closing?.RemoveCallbacksAndMessages(null);
		pulse?.Cancel();
		base.OnDestroy();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Shows the screen on a locked and dark phone.
	/// </summary>
	private void ShowOverLockScreen()
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(27))
		{
			SetShowWhenLocked(true);
			SetTurnScreenOn(true);
		}
		else
		{
			Window?.AddFlags(WindowManagerFlags.ShowWhenLocked | WindowManagerFlags.TurnScreenOn);
		}

		Window?.AddFlags(WindowManagerFlags.KeepScreenOn);
	}

	/// <summary>
	/// Shows the alarm that sounds now, or the one whose notification waits, or closes when there is neither.
	/// </summary>
	private void Draw()
	{
		var ringer = HostServices.Get<AlarmRinger>();
		var sounding = ringer.Ringing;
		var alarm = sounding ?? Waiting(ringer);
		closing?.RemoveCallbacksAndMessages(null);
		if (alarm is null)
		{
			// The alarm ended, before the screen opened or while it showed.
			Finish();
			return;
		}

		if (sounding is null)
		{
			CloseAfterTheTimeLimit();
		}

		SetContentView(Resource.Layout.alarm_ring);
		ShowWords(alarm);
		ShowChoices(alarm, isSounding: sounding is not null);
		Pulse(isSounding: sounding is not null);
	}

	/// <summary>
	/// Lets the alarm service ring an alarm that only a notification shows. The next notification of any app silences such
	/// an alarm and leaves it vibrating. Android allows the start of the service while this screen shows. An alarm that is
	/// too late to ring stays a notification, because the service would end it as missed under the person's hands.
	/// </summary>
	private void TakeOverFromNotification()
	{
		var ringer = HostServices.Get<AlarmRinger>();
		if (ringer.Ringing is not null || Waiting(ringer) is not { } alarm || ringer.IsTooLate(alarm) || alarm.StableId == triedToRing)
		{
			return;
		}

		triedToRing = alarm.StableId;
		try
		{
			ContextCompat.StartForegroundService(this, AlarmIntents.For(this, typeof(AlarmRingService), AlarmIntents.Ring, alarm.RequestCode, alarm.StableId));
		}
		catch (Java.Lang.RuntimeException exception)
		{
			// The notification stays and has its own Dismiss button.
			Android.Util.Log.Warn(AlarmIntents.Tag, $"The alarm stays a notification: {exception.GetType().Name}.");
		}
	}

	/// <summary>
	/// Writes the time and the words of the alarm.
	/// </summary>
	/// <param name="alarm">The alarm on the screen.</param>
	private void ShowWords(ArmedAlarm alarm)
	{
		// Written as in the body under it, which follows the language of the app and not that of the phone.
		var time = alarm.WakeLocal.ToString("t", HostServices.Get<Veyra.ViewModels.Localization.ILocalizer>().Culture);
		var clock = Find<TextView>(Resource.Id.alarm_ring_time);
		clock.Text = time;
		clock.SetTextSize(ComplexUnitType.Dip, ClockSize(clock, time));
		Find<TextView>(Resource.Id.alarm_ring_title).Text = alarm.Title;
		Find<TextView>(Resource.Id.alarm_ring_body).Text = alarm.Body;
	}

	/// <summary>
	/// Offers to postpone and to stop the alarm. A notification that only waits can be dismissed; postponing needs the alarm
	/// service.
	/// </summary>
	/// <param name="alarm">The alarm on the screen.</param>
	/// <param name="isSounding">Whether the alarm service sounds it now.</param>
	private void ShowChoices(ArmedAlarm alarm, bool isSounding)
	{
		var texts = HostServices.Texts();
		var snooze = Find<Android.Widget.Button>(Resource.Id.alarm_ring_snooze);
		snooze.Visibility = isSounding && alarm.Snoozes < AlarmBook.MaximumSnoozes ? ViewStates.Visible : ViewStates.Gone;
		Offer(snooze, texts.Snooze, () => ToService(AlarmIntents.Snooze, alarm));
		Action dismiss = isSounding
			? () => ToService(AlarmIntents.Dismiss, alarm)
			: () => SendBroadcast(AlarmIntents.ForOccurrence(this, typeof(AlarmReceiver), AlarmIntents.Dismiss, alarm.RequestCode, alarm.StableId));
		Offer(Find<Android.Widget.Button>(Resource.Id.alarm_ring_dismiss), texts.Dismiss, dismiss);
	}

	/// <summary>
	/// Lets the sun pulse while the alarm sounds. Android leaves it still for a person who switched animations off.
	/// </summary>
	/// <param name="isSounding">Whether the alarm service sounds it now.</param>
	private void Pulse(bool isSounding)
	{
		pulse?.Cancel();
		pulse = null;
		if (!isSounding)
		{
			return;
		}

		pulse = ObjectAnimator.OfPropertyValuesHolder(
			Find<ImageView>(Resource.Id.alarm_ring_sun),
			PropertyValuesHolder.OfFloat("scaleX", 1f, PulseScale)!, // Android always makes the holder.
			PropertyValuesHolder.OfFloat("scaleY", 1f, PulseScale)!); // Android always makes the holder.
		pulse.SetDuration(PulseMillis);
		pulse.RepeatCount = ValueAnimator.Infinite;
		pulse.RepeatMode = ValueAnimatorRepeatMode.Reverse;
		pulse.Start();
	}

	/// <summary>
	/// Finds the largest size at which the time fits on one line. The clock is large already, so it follows the width of the
	/// screen and not the text size of the phone.
	/// </summary>
	/// <param name="clock">The view that shows the time, for its font.</param>
	/// <param name="time">The time as it is written.</param>
	/// <returns>The size in device-independent pixels.</returns>
	private float ClockSize(TextView clock, string time)
	{
		if (Resources?.DisplayMetrics is not { Density: > 0 } metrics || clock.Paint is not { TextSize: > 0 } paint)
		{
			return SmallestClock;
		}

		var available = (metrics.WidthPixels / metrics.Density) - ClockMargin;
		var widthPerUnit = paint.MeasureText(time) / paint.TextSize;
		return widthPerUnit > 0 ? Math.Clamp(available / widthPerUnit, SmallestClock, LargestClock) : LargestClock;
	}

	/// <summary>
	/// Finds the alarm of the notification that opened the screen.
	/// </summary>
	/// <param name="ringer">Knows the alarms.</param>
	/// <returns>The alarm, or null when it ended.</returns>
	private ArmedAlarm? Waiting(AlarmRinger ringer)
	{
		if (AlarmIntents.Read(Intent) is not { } target)
		{
			return null;
		}

		return ringer.FindShown(target.RequestCode, target.StableId, AlarmReceiver.Unknown(target.RequestCode, target.StableId));
	}

	/// <summary>
	/// Closes a screen nobody touches, so that it does not keep the phone lit after its alarm counts as missed.
	/// </summary>
	private void CloseAfterTheTimeLimit()
	{
		closing ??= new Handler(Looper.MainLooper!); // Every app has a main looper.
		closing.PostDelayed(Finish, (long)(AlarmRegistrar.NoticeLimit + TimeSpan.FromMinutes(1)).TotalMilliseconds);
	}

	/// <summary>
	/// Tells the running alarm service what to do.
	/// </summary>
	/// <param name="action">The action.</param>
	/// <param name="alarm">The alarm.</param>
	private void ToService(string action, ArmedAlarm alarm) =>
		StartService(AlarmIntents.For(this, typeof(AlarmRingService), action, alarm.RequestCode, alarm.StableId));

	/// <summary>
	/// Names a button and has it do something and close the screen.
	/// </summary>
	/// <param name="button">The button, new with each drawing.</param>
	/// <param name="label">The label.</param>
	/// <param name="choose">What it does.</param>
	private void Offer(Android.Widget.Button button, string label, Action choose)
	{
		button.Text = label;
		button.Click += (_, _) =>
		{
			choose();
			Finish();
		};
	}

	/// <summary>
	/// Gets a view of the layout.
	/// </summary>
	/// <typeparam name="TView">The type of the view.</typeparam>
	/// <param name="id">The identifier in <c>alarm_ring.xml</c>.</param>
	/// <returns>The view.</returns>
	/// <exception cref="InvalidOperationException">The layout has no such view.</exception>
	private TView Find<TView>(int id)
		where TView : View =>
		FindViewById<TView>(id) ?? throw new InvalidOperationException($"The ringing layout has no view {id}.");

	/// <summary>
	/// Closes the screen when ringing ends elsewhere.
	/// </summary>
	/// <param name="sender">The source.</param>
	/// <param name="arguments">Nothing.</param>
	private void OnChanged(object? sender, EventArgs arguments) => RunOnUiThread(Draw);
	#endregion
}
