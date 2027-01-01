namespace Veyra.Mobile.Reminders;

using Android.Content;
using Android.Widget;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records the drink of the quick action on a water reminder or the widget, without opening the app.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class WaterActionReceiver : BroadcastReceiver
{
	#region Public Methods
	/// <inheritdoc />
	public override void OnReceive(Context? context, Intent? intent)
	{
		if (context is null || intent is null || !string.Equals(intent.Action, ReminderIntents.AddWater, StringComparison.Ordinal))
		{
			return;
		}

		// Without a request code the tap came from the widget.
		var code = intent.GetIntExtra(ReminderIntents.Code, -1);
		var source = code < 0 ? WaterSource.QuickAmount : WaterSource.Reminder;
		HostServices.Continue(this, async cancellationToken =>
		{
			await HostServices.Get<DeviceRestore>().ApplyLanguageAsync(cancellationToken).ConfigureAwait(false);
			var water = HostServices.Get<QuickWater>();
			var added = await water.AddAsync(source, cancellationToken).ConfigureAwait(false);
			var texts = HostServices.Texts();
			var answer = added is { } amount
				? string.Format(System.Globalization.CultureInfo.CurrentCulture, texts.WaterSaved, amount)
				: texts.OpenApp;
			MainThread.BeginInvokeOnMainThread(() => Toast.MakeText(context, answer, ToastLength.Short)?.Show());
			if (added is not null && code >= 0)
			{
				NotificationCenter.Cancel(context, code, ReminderIntents.Tag);
			}

			// The person already has the answer; sending is best effort within the broadcast's time.
			await water.SendAsync(cancellationToken).ConfigureAwait(false);
		});
	}
	#endregion
}
