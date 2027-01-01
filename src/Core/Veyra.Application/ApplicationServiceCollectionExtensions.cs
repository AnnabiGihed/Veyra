namespace Veyra.Application;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pivot.Framework.Application.Behaviors;
using Pivot.Framework.Application.Messaging;
using Veyra.Application.Features.Accounts.Services;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.FoodTracking;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Hydration;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Notifications;
using Veyra.Application.Features.Notifications.Events;
using Veyra.Application.Features.Notifications.Sources;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Setup;
using Veyra.Application.Features.Shared;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Shopping.Complete;
using Veyra.Application.Features.Shopping.Skip;
using Veyra.Application.Features.Today;
using Veyra.Application.Features.Today.Sources;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the use cases, their validators and the application services.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
	#region Public Methods
	/// <summary>
	/// Registers the application layer.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <returns>The same service collection.</returns>
	public static IServiceCollection AddVeyraApplication(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		services.TryAddSingleton(TimeProvider.System);
		services.AddPivotMediator(options => options
			.RegisterServicesFromAssemblyContaining<FeatureGate>()
			.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>)));
		services.AddValidatorsFromAssembly(AssemblyReference.Assembly);
		services.AddScoped<AccountErasure>();
		services.AddScoped<IFeatureGate, FeatureGate>();
		services.AddScoped<IReplayGuard, ReplayGuard>();
		services.AddScoped<PlanningReader>();
		services.AddScoped<AccountCalendar>();
		services.AddScoped<IHealthPolicyGate, HealthPolicyGate>();
		services.AddScoped<HealthReader>();
		services.AddScoped<TargetEligibilityReview>();
		services.AddScoped<HydrationTargetReader>();
		services.AddScoped<ActivityEstimator>();
		services.AddScoped<DeletedImports>();
		services.AddScoped<WeightImporter>();
		services.AddScoped<SleepImporter>();
		services.AddScoped<ActivityImporter>();
		services.AddScoped<StepImporter>();
		services.AddScoped<CatalogReader>();
		services.AddScoped<IAuditTrail, AuditTrail>();
		services.AddScoped<MealInputReader>();
		services.AddScoped<MealTargetReader>();
		services.AddScoped<UnknownBarcodeReview>();
		services.AddScoped<MealPlanRevisions>();
		services.AddScoped<FoodSnapshotReader>();
		services.AddScoped<PantryViews>();
		services.AddScoped<IMealDemandReader, MealDemandReader>();
		services.AddScoped<IWorkCalendar, WorkCalendar>();
		services.AddScoped<ShoppingListBuilder>();
		services.AddScoped<ShoppingSafety>();
		services.AddScoped<ShoppingViews>();
		services.AddScoped<ShoppingListAccess>();
		services.AddScoped<BoughtItemStocker>();
		services.AddScoped<FallbackProposer>();
		services.AddScoped<StorePriceReader>();
		services.AddScoped<PriceBatchWriter>();
		services.AddScoped<PriceImporter>();
		AddDayServices(services);
		return services;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Registers what Today, the reminders and the sync hints are composed from.
	/// </summary>
	/// <param name="services">The service collection.</param>
	private static void AddDayServices(IServiceCollection services)
	{
		services.AddScoped<HydrationPacer>();
		services.AddScoped<ShoppingTripReader>();
		services.AddScoped<ProposalCloser>();
		services.AddScoped<SyncHintDispatcher>();
		services.AddScoped<EndedSessionDevices>();
		services.AddScoped<ReminderService>();
		services.AddScoped<BodySetupReader>();
		services.AddScoped<SetupStatusReader>();
		AddReminderSources(services);
		AddTodaySources(services);
	}

	/// <summary>
	/// Registers the reminder proposals of every module.
	/// </summary>
	/// <param name="services">The service collection.</param>
	private static void AddReminderSources(IServiceCollection services)
	{
		services.AddScoped<IReminderSource, RoutineReminderSource>();
		services.AddScoped<IReminderSource, WaterReminderSource>();
		services.AddScoped<IReminderSource, MealReminderSource>();
		services.AddScoped<IReminderSource, ActivityReminderSource>();
		services.AddScoped<IReminderSource, SupplementReminderSource>();
		services.AddScoped<IReminderSource, ShoppingReminderSource>();
		services.AddScoped<IReminderSource, WeighInReminderSource>();
		services.AddScoped<IReminderSource, CheckInReminderSource>();
		services.AddScoped<IReminderSource, SetupReminderSource>();
	}

	/// <summary>
	/// Registers the Today section of every module, in the order they are filled.
	/// </summary>
	/// <param name="services">The service collection.</param>
	private static void AddTodaySources(IServiceCollection services)
	{
		services.AddScoped<ITodaySource, SleepTodaySource>();
		services.AddScoped<ITodaySource, RoutineTodaySource>();
		services.AddScoped<ITodaySource, MealTodaySource>();
		services.AddScoped<ITodaySource, HydrationTodaySource>();
		services.AddScoped<ITodaySource, FoodTodaySource>();
		services.AddScoped<ITodaySource, ActivityTodaySource>();
		services.AddScoped<ITodaySource, SupplementTodaySource>();
		services.AddScoped<ITodaySource, ShoppingTodaySource>();
	}
	#endregion
}
