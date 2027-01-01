namespace Veyra.Mobile;

using Microsoft.Extensions.Logging;
using Veyra.Mobile.Alarms;
using Veyra.Mobile.Device;
using Veyra.Mobile.Export;
using Veyra.Mobile.Health;
using Veyra.Mobile.Reminders;
using Veyra.Mobile.Security;
using Veyra.Mobile.SignIn;
using Veyra.Mobile.Widget;
using Veyra.Shared;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the host: the app's services plus the Android adapters. Building it reads no file, so it also works
///               before the first unlock.
/// </summary>
public static class MauiProgram
{
	#region Factory Methods
	/// <summary>
	/// Creates the host used by the Android application.
	/// </summary>
	/// <returns>The MAUI host.</returns>
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder.UseMauiApp<App>();
		builder.Logging.AddProvider(new AndroidLogProvider());
		builder.Services.AddMauiBlazorWebView();

		// Before the app's services, which register "no location" only when the host has none.
		builder.Services.AddSingleton<IPositionSource, AndroidPositionSource>();
		builder.Services.AddSingleton<IDeviceLocation, CoarseDeviceLocation>();
		builder.Services.AddVeyraApp(new Uri($"{VeyraBuild.ApiBaseUrl.TrimEnd('/')}/"), FileSystem.AppDataDirectory);
		AddAdapters(builder.Services);
		builder.Services.AddSingleton<QuickWater>();
		builder.Services.AddSingleton<DeviceRestore>();
		AddAlarmDelivery(builder.Services);
		var app = builder.Build();
		KeepWidgetCurrent(app.Services);
		return app;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Registers what rings alarms without the app: the book in device-protected storage and the journal to the delivery log.
	/// </summary>
	/// <param name="services">The services.</param>
	private static void AddAlarmDelivery(IServiceCollection services)
	{
		// The log writes to logcat only, so it can be resolved before the first unlock as well.
		services.AddSingleton(provider => new AlarmBook(
			Path.Combine(DeviceProtectedDirectory(), "alarm-book.json"),
			provider.GetRequiredService<ILogger<AlarmBook>>()));
		services.AddSingleton<IAlarmDeliveryBacklog>(provider => provider.GetRequiredService<AlarmBook>());
		services.AddSingleton<IAlarmPlatform, AndroidAlarmPlatform>();
		services.AddSingleton<AlarmRegistrar>();
		services.AddSingleton<AlarmRinger>();
		services.AddSingleton<IAlarmDeliveryLog>(provider => provider.GetRequiredService<AlarmCoordinator>());
		services.AddSingleton(provider => new AlarmJournal(
			provider.GetRequiredService<IAlarmDeliveryLog>(),
			() => DeviceEventReceiver.IsUnlocked(Android.App.Application.Context),
			provider.GetRequiredService<ILogger<AlarmJournal>>()));
	}

	/// <summary>
	/// Redraws the home screen widget when the language or the session changes, also in a process without a screen.
	/// </summary>
	/// <param name="services">The built services; resolving these two reads no file.</param>
	private static void KeepWidgetCurrent(IServiceProvider services)
	{
		services.GetRequiredService<ILocalizer>().Changed += (_, _) => WaterWidgetProvider.Refresh(Android.App.Application.Context);

		// Reading a signed-out session reports it again every time, and drawing the widget reads the session: only a state
		// that differs may redraw, or the two would call each other for ever.
		var sessions = services.GetRequiredService<ISessionManager>();
		var drawn = sessions.State;
		sessions.Changed += (_, _) =>
		{
			if (sessions.State != drawn)
			{
				drawn = sessions.State;
				WaterWidgetProvider.Refresh(Android.App.Application.Context);
			}
		};
	}

	/// <summary>
	/// Finds the folder that is readable before the first unlock.
	/// </summary>
	/// <returns>The path.</returns>
	private static string DeviceProtectedDirectory()
	{
		var context = Android.App.Application.Context;
		var storage = context.CreateDeviceProtectedStorageContext() ?? context;
		return storage.FilesDir?.AbsolutePath ?? FileSystem.AppDataDirectory;
	}

	/// <summary>
	/// Registers what Android provides.
	/// </summary>
	/// <param name="services">The services.</param>
	private static void AddAdapters(IServiceCollection services)
	{
		services.AddSingleton<IContentProtector, KeystoreContentProtector>();
		services.AddSingleton<IGoogleSignInProvider, CredentialManagerSignIn>();
		services.AddSingleton<IAlarmScheduler, AlarmScheduler>();
		services.AddSingleton<ReminderScheduler>();
		services.AddSingleton<IReminderScheduler>(provider => provider.GetRequiredService<ReminderScheduler>());
		services.AddSingleton<IReminderReset>(provider => provider.GetRequiredService<ReminderScheduler>());
		services.AddSingleton<IDeviceReset>(provider => new DeviceReset(
			FileSystem.AppDataDirectory,
			provider.GetRequiredService<IAlarmScheduler>(),
			provider.GetRequiredService<IReminderReset>(),
			provider.GetRequiredService<IContentProtector>()));
		services.AddSingleton<IDevicePermissions, AndroidDevicePermissions>();
		services.AddSingleton<IDeviceZone, AndroidDeviceZone>();
		services.AddSingleton<IBackButton, AndroidBackButton>();
		services.AddSingleton<Veyra.ViewModels.Platform.IConnectivity, AndroidConnectivity>();
		services.AddSingleton<IExportSaver, DocumentExportSaver>();
		services.AddSingleton<IPushRegistration, NoPushRegistration>();
		services.AddSingleton<IHealthConnectReader, HealthConnectReader>();
		services.AddSingleton<ISessionBoundData, DeviceCleanup>();
	}
	#endregion
}
