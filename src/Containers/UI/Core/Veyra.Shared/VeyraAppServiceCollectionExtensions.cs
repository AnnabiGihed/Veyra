namespace Veyra.Shared;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Radzen;
using Veyra.Shared.Localization;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Demo;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Synchronization;
using ILocalizer = Veyra.ViewModels.Localization.ILocalizer;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers everything of the phone app that does not depend on Android. The host registers the adapters:
///               IContentProtector, IGoogleSignInProvider, IAlarmScheduler, IReminderScheduler, IDevicePermissions,
///               IDeviceZone, IConnectivity, IExportSaver, IPushRegistration and IHealthConnectReader.
/// </summary>
public static class VeyraAppServiceCollectionExtensions
{
	#region Public Methods
	/// <summary>
	/// Adds the app services as singletons and the screen view models as transients.
	/// </summary>
	/// <param name="services">The host's services.</param>
	/// <param name="apiBaseAddress">The address of the API, ending with a slash.</param>
	/// <param name="dataDirectory">The app's private folder for the encrypted files.</param>
	/// <returns>The same services.</returns>
	public static IServiceCollection AddVeyraApp(this IServiceCollection services, Uri apiBaseAddress, string dataDirectory)
	{
		ArgumentNullException.ThrowIfNull(apiBaseAddress);
		ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
		services.AddRadzenComponents();
		services.AddSingleton(TimeProvider.System);
		services.AddSingleton<ILocalizer, Localizer>();

		// A host with location or a Back button registers its own after this; the last registration wins.
		services.TryAddSingleton<IDeviceLocation, NoDeviceLocation>();
		services.TryAddSingleton<IBackButton, NoBackButton>();
		services.AddSingleton<IApiTransport>(_ => new ApiTransport(new HttpClient { BaseAddress = apiBaseAddress, Timeout = TimeSpan.FromSeconds(30) }));
		AddStorage(services, dataDirectory);
		AddScreens(services);
		return services;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Registers the encrypted files kept on the phone.
	/// </summary>
	/// <param name="services">The collection being filled.</param>
	/// <param name="dataDirectory">The private folder of the app where the files are written.</param>
	private static void AddStorage(IServiceCollection services, string dataDirectory)
	{
		IProtectedFile File(IServiceProvider provider, string name) =>
			new AtomicProtectedFile(Path.Combine(dataDirectory, name), provider.GetRequiredService<IContentProtector>());

		services.AddSingleton<ITokenStore>(provider => new ProtectedTokenStore(File(provider, StoredFiles.Session)));
		services.AddSingleton(provider => ActivatorUtilities.CreateInstance<ProtectedReadCache>(provider, File(provider, StoredFiles.Cache)));
		services.AddSingleton<IReadCache>(provider => provider.GetRequiredService<ProtectedReadCache>());
		services.AddSingleton<ISessionManager>(provider => new SessionManager(
			provider.GetRequiredService<IApiTransport>(),
			provider.GetRequiredService<ITokenStore>(),
			provider.GetRequiredService<IGoogleSignInProvider>(),
			() => provider.GetServices<ISessionBoundData>(),
			provider.GetRequiredService<TimeProvider>()));
		services.AddSingleton<DemoData>();
		services.AddSingleton<DemoApiClient>();
		services.AddSingleton<IApiClient>(provider => new ModeApiClient(
			new ApiClient(provider.GetRequiredService<IApiTransport>(), provider.GetRequiredService<ISessionManager>()),
			provider.GetRequiredService<DemoApiClient>(),
			provider.GetRequiredService<ISessionManager>()));
		services.AddSingleton(provider => ActivatorUtilities.CreateInstance<OfflineOutbox>(provider, File(provider, StoredFiles.Actions)));
		services.AddSingleton(provider => ActivatorUtilities.CreateInstance<DraftStore>(provider, File(provider, StoredFiles.Drafts)));
		services.AddSingleton<IDraftStore>(provider => provider.GetRequiredService<DraftStore>());
		services.AddSingleton<DraftSubmitter>();
		services.AddSingleton(provider => ActivatorUtilities.CreateInstance<AlarmCoordinator>(provider, File(provider, StoredFiles.Alarms)));
		services.AddSingleton(provider => ActivatorUtilities.CreateInstance<ReminderCoordinator>(provider, File(provider, StoredFiles.Reminders)));
		services.AddSingleton<IOfflineOutbox>(provider => provider.GetRequiredService<OfflineOutbox>());
		services.AddSingleton<IAlarmCoordinator>(provider => provider.GetRequiredService<AlarmCoordinator>());
		services.AddSingleton<IReminderCoordinator>(provider => provider.GetRequiredService<ReminderCoordinator>());
		services.AddSingleton<ISessionBoundData>(provider => provider.GetRequiredService<OfflineOutbox>());
		services.AddSingleton<ISessionBoundData>(provider => provider.GetRequiredService<DraftStore>());
		services.AddSingleton<ISessionBoundData>(provider => provider.GetRequiredService<AlarmCoordinator>());
		services.AddSingleton<ISessionBoundData>(provider => provider.GetRequiredService<ReminderCoordinator>());
		services.AddSingleton<ISessionBoundData>(provider => provider.GetRequiredService<ProtectedReadCache>());
		services.AddSingleton<IDeviceSynchronizer, DeviceSynchronizer>();
	}

	/// <summary>
	/// Registers one view model for every screen, a new one for each visit.
	/// </summary>
	/// <param name="services">The collection being filled.</param>
	private static void AddScreens(IServiceCollection services)
	{
		services.AddTransient<ScreenServices>();
		services.AddTransient<SignInViewModel>();
		services.AddTransient<PrivacyViewModel>();
		services.AddTransient<TodayViewModel>();
		services.AddTransient<SetupViewModel>();
		services.AddTransient<SleepViewModel>();
		services.AddTransient<RoutinesViewModel>();
		services.AddTransient<ChecklistViewModel>();
		services.AddTransient<SleepLogViewModel>();
		services.AddTransient<DayOverridesViewModel>();
		services.AddTransient<AlarmsViewModel>();
		services.AddTransient<WaterViewModel>();
		services.AddTransient<MealPreferencesViewModel>();
		services.AddTransient<MealsViewModel>();
		services.AddTransient<FoodLogViewModel>();
		services.AddTransient<OwnFoodsViewModel>();
		services.AddTransient<OwnRecipesViewModel>();
		services.AddTransient<ShoppingViewModel>();
		services.AddTransient<ShoppingPreferencesViewModel>();
		services.AddTransient<PantryViewModel>();
		services.AddTransient<HealthViewModel>();
		services.AddTransient<CheckInsViewModel>();
		services.AddTransient<GuidanceViewModel>();
		services.AddTransient<ActivityViewModel>();
		services.AddSingleton<ExerciseGuides>();
		services.AddTransient<GymViewModel>();
		services.AddTransient<GymRoutineViewModel>();
		services.AddTransient<ExercisesViewModel>();
		services.AddTransient<GymCardViewModel>();
		services.AddTransient<GymProgressViewModel>();
		services.AddTransient<NightViewModel>();
		services.AddTransient<SupplementsViewModel>();
		services.AddTransient<ProfileViewModel>();
		services.AddTransient<SettingsViewModel>();
		services.AddTransient<StatusViewModel>();
	}
	#endregion
}
