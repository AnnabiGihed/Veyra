namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the ringing screen over the lock screen. It is built from native views, so that an alarm never depends on
///               the web view.
/// </summary>
[Activity(Theme = "@android:style/Theme.Material.NoActionBar", Exported = false, DirectBootAware = true, ExcludeFromRecents = true, TaskAffinity = "", LaunchMode = LaunchMode.SingleInstance)]
public sealed class AlarmRingActivity : Activity
{
	#region Constants
	/// <summary>
	/// The size of the title text.
	/// </summary>
	private const float TitleSize = 34f;

	/// <summary>
	/// The size of the other text.
	/// </summary>
	private const float TextSize = 20f;

	/// <summary>
	/// The space around the content, in pixels.
	/// </summary>
	private const int Space = 48;
	#endregion

	#region Fields
	/// <summary>
	/// Closes the screen of a waiting notification after its time limit.
	/// </summary>
	private Handler? closing;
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

		var texts = HostServices.Texts();
		var layout = new LinearLayout(this) { Orientation = Android.Widget.Orientation.Vertical };
		layout.SetGravity(GravityFlags.Center);
		layout.SetPadding(Space, Space, Space, Space);

		// Written as in the body under it, which follows the language of the app and not that of the phone.
		layout.AddView(Line(alarm.WakeLocal.ToString("t", HostServices.Get<Veyra.ViewModels.Localization.ILocalizer>().Culture), TitleSize));
		layout.AddView(Line(alarm.Title, TextSize));
		layout.AddView(Line(alarm.Body, TextSize));

		// A notification that only waits can be dismissed; postponing needs the alarm service.
		if (sounding is not null && alarm.Snoozes < AlarmBook.MaximumSnoozes)
		{
			layout.AddView(Choice(texts.Snooze, () => ToService(AlarmIntents.Snooze, alarm)));
		}

		Action dismiss = sounding is null
			? () => SendBroadcast(AlarmIntents.ForOccurrence(this, typeof(AlarmReceiver), AlarmIntents.Dismiss, alarm.RequestCode, alarm.StableId))
			: () => ToService(AlarmIntents.Dismiss, alarm);
		layout.AddView(Choice(texts.Dismiss, dismiss));
		SetContentView(layout);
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
	/// Builds a centred line of text.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <param name="size">Its size.</param>
	/// <returns>A new, centred text view that is not yet in the layout.</returns>
	private TextView Line(string text, float size)
	{
		var view = new TextView(this) { Text = text, TextSize = size };
		view.Gravity = GravityFlags.Center;
		return view;
	}

	/// <summary>
	/// Builds a large button that does something and closes the screen.
	/// </summary>
	/// <param name="label">The label.</param>
	/// <param name="choose">What it does.</param>
	/// <returns>A full-width button that runs <paramref name="choose"/> and then closes the screen.</returns>
	private Android.Widget.Button Choice(string label, Action choose)
	{
		var button = new Android.Widget.Button(this) { Text = label, TextSize = TextSize };
		button.SetPadding(Space, Space, Space, Space);
		button.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
		button.Click += (_, _) =>
		{
			choose();
			Finish();
		};
		return button;
	}

	/// <summary>
	/// Closes the screen when ringing ends elsewhere.
	/// </summary>
	/// <param name="sender">The source.</param>
	/// <param name="arguments">Nothing.</param>
	private void OnChanged(object? sender, EventArgs arguments) => RunOnUiThread(Draw);
	#endregion
}
