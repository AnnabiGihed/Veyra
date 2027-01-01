namespace Veyra.Mobile;

using Microsoft.AspNetCore.Components.WebView.Maui;
using Veyra.Mobile.Alarms;
using Veyra.Mobile.Device;
using Veyra.Shared;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Provides the native window that hosts the app's screens, and brings the phone up to date on start, resume
///               and reconnect.
/// </summary>
public sealed class App : Microsoft.Maui.Controls.Application
{
	#region Fields
	/// <summary>
	/// Brings the phone and the server in line.
	/// </summary>
	private readonly IDeviceSynchronizer synchronizer;

	/// <summary>
	/// Registers again what is stored.
	/// </summary>
	private readonly DeviceRestore restore;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="App"/> class.
	/// </summary>
	/// <param name="synchronizer">Brings the phone and the server in line.</param>
	/// <param name="restore">Registers again what is stored.</param>
	/// <param name="connectivity">Reports a returning network.</param>
	public App(IDeviceSynchronizer synchronizer, DeviceRestore restore, Veyra.ViewModels.Platform.IConnectivity connectivity)
	{
		ArgumentNullException.ThrowIfNull(connectivity);

		// The screens have one, light design; without this the system's dark mode would darken only what surrounds them.
		UserAppTheme = Microsoft.Maui.ApplicationModel.AppTheme.Light;

		// MAUI pans the window by default, which leaves the whole web view, and the field in it, under the keyboard.
		Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(
			this,
			Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Resize);
		this.synchronizer = synchronizer;
		this.restore = restore;
		connectivity.Changed += (_, _) =>
		{
			if (connectivity.IsOnline)
			{
				HostServices.Forget(this.synchronizer.SynchronizeAsync);
			}
		};
	}
	#endregion

	#region Overrides
	/// <inheritdoc />
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var webView = new BlazorWebView
		{
			HostPage = "wwwroot/index.html",
			RootComponents =
			{
				new RootComponent { Selector = "#app", ComponentType = typeof(VeyraApp) },
			},
		};

		// By default the page runs under the status bar, the navigation bar and the keyboard.
		var window = new Window(new ContentPage { Content = webView, SafeAreaEdges = SafeAreaEdges.All });
		window.Created += (_, _) => HostServices.Forget(async cancellationToken =>
		{
			// Asked before the restore, which registers the alarms again as late notifications.
			var context = Android.App.Application.Context;
			var registrar = HostServices.Get<AlarmRegistrar>();
			if (registrar.HasLostExact(AndroidDevicePermissions.CanScheduleExactAlarms(context)))
			{
				AlarmNotifications.ExactAlarmsOff(context);
			}

			// A delivery the process did not survive is made up for, or reported as missed.
			registrar.RecoverSilent(HostServices.Get<AlarmRinger>().Ringing?.RequestCode);
			await restore.RestoreAsync(cancellationToken).ConfigureAwait(false);
		});
		window.Resumed += (_, _) =>
		{
			// The person may come back from the system settings, where they allowed what a warning asked for.
			AlarmNotifications.ClearExactAlarmsOff(Android.App.Application.Context);
			HostServices.Forget(synchronizer.SynchronizeAsync);
		};

		// The widget shows the first quick amount, which the person changes in the app and sees on the home screen afterwards.
		window.Stopped += (_, _) => Widget.WaterWidgetProvider.Refresh(Android.App.Application.Context);
		return window;
	}
	#endregion
}
