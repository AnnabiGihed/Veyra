namespace Veyra.Mobile.Widget;

using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Widget;
using Veyra.Mobile.Alarms;
using Veyra.Mobile.Device;
using Veyra.Mobile.Reminders;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Draws the optional home screen widget: one button that adds the person's first quick amount of water.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false, Label = "Veyra +")]
[IntentFilter([AppWidgetManager.ActionAppwidgetUpdate])]
[MetaData("android.appwidget.provider", Resource = "@xml/water_widget_info")]
public sealed class WaterWidgetProvider : AppWidgetProvider
{
	#region Constants
	/// <summary>
	/// The request code of the widget's tap; reminders and alarms use zero, the test alarm, and positive codes.
	/// </summary>
	private const int TapRequestCode = -100;
	#endregion

	#region Public Methods
	/// <summary>
	/// Has every placed widget drawn again, because what it shows can have changed. Does nothing before the first unlock,
	/// when Android does not answer about widgets.
	/// </summary>
	/// <param name="context">The context.</param>
	public static void Refresh(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (!DeviceEventReceiver.IsUnlocked(context) || AppWidgetManager.GetInstance(context) is not { } manager)
		{
			return;
		}

		using var provider = new ComponentName(context, Java.Lang.Class.FromType(typeof(WaterWidgetProvider)));
		if (manager.GetAppWidgetIds(provider) is not { Length: > 0 } ids)
		{
			return;
		}

		var update = new Intent(context, typeof(WaterWidgetProvider));
		update.SetAction(AppWidgetManager.ActionAppwidgetUpdate);
		update.PutExtra(AppWidgetManager.ExtraAppwidgetIds, ids);
		context.SendBroadcast(update);
	}

	/// <inheritdoc />
	public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
	{
		if (context is null || appWidgetManager is null || appWidgetIds is null)
		{
			return;
		}

		HostServices.Continue(this, async cancellationToken =>
		{
			await HostServices.Get<DeviceRestore>().ApplyLanguageAsync(cancellationToken).ConfigureAwait(false);
			var amount = await HostServices.Get<QuickWater>().AmountAsync(cancellationToken).ConfigureAwait(false);
			var tap = new Intent(context, typeof(WaterActionReceiver));
			tap.SetAction(ReminderIntents.AddWater);
			using var views = new RemoteViews(context.PackageName, Resource.Layout.water_widget);
			views.SetTextViewText(
				Resource.Id.water_widget_add,
				string.Format(System.Globalization.CultureInfo.CurrentCulture, HostServices.Texts().AddWater, amount));
			views.SetOnClickPendingIntent(
				Resource.Id.water_widget_add,
				ReminderIntents.Broadcast(context, TapRequestCode, tap, PendingIntentFlags.UpdateCurrent));
			appWidgetManager.UpdateAppWidget(appWidgetIds, views);
		});
	}
	#endregion
}
