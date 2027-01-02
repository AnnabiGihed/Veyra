namespace Veyra.ViewModels.Api;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the typed calls the phone makes, following docs/api/openapi.json.
/// </summary>
public static class Endpoints
{
	#region Constants
	/// <summary>
	/// The pantry items asked for at once.
	/// </summary>
	public const int PantryPageSize = 100;

	/// <summary>
	/// The most ingredients the server names in one call.
	/// </summary>
	public const int MaximumIngredientIds = 100;

	/// <summary>
	/// The most own items or ingredients asked for at once.
	/// </summary>
	private const int PageSize = 50;
	#endregion

	#region Sessions And Account
	/// <summary>
	/// Asks for the nonce of a sign-in.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<SignInChallenge> CreateChallenge() => new(HttpMethod.Post, "sessions/challenges");

	/// <summary>
	/// Signs in with a Google identity token.
	/// </summary>
	/// <param name="body">The Google credential and the nonce that was challenged.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SessionTokens> CreateSession(CreateSessionRequest body) => new(HttpMethod.Post, "sessions", body);

	/// <summary>
	/// Renews a session.
	/// </summary>
	/// <param name="body">The refresh token to exchange.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SessionTokens> RefreshSession(RefreshSessionRequest body) => new(HttpMethod.Post, "sessions/refresh", body);

	/// <summary>
	/// Ends this device's session.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteSession() => new(HttpMethod.Delete, "sessions/current");

	/// <summary>
	/// Reads the account.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<AccountProfile> Account() => new(HttpMethod.Get, "account");

	/// <summary>
	/// Deletes the account and its records.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteAccount() => new(HttpMethod.Delete, "account");

	/// <summary>
	/// Changes or removes the name of the person.
	/// </summary>
	/// <param name="body">The new name.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<AccountProfile> ChangeName(ChangeNameRequest body) => new(HttpMethod.Put, "account/name", body);

	/// <summary>
	/// Changes the language and home time zone.
	/// </summary>
	/// <param name="body">The new language and time zone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<AccountProfile> ChangePreferences(ChangePreferencesRequest body) => new(HttpMethod.Put, "account/preferences", body);

	/// <summary>
	/// Reads a copy of the account data.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<AccountExport> Export() => new(HttpMethod.Get, "account/export");
	#endregion

	#region Privacy
	/// <summary>
	/// Reads features and consents.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<PrivacyOverview> Privacy() => new(HttpMethod.Get, "privacy");

	/// <summary>
	/// Switches a feature on.
	/// </summary>
	/// <param name="feature">The part of the app to switch on.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PrivacyOverview> EnableFeature(VeyraFeature feature) => new(HttpMethod.Put, $"privacy/features/{feature}");

	/// <summary>
	/// Switches a feature off.
	/// </summary>
	/// <param name="feature">The part of the app to switch off.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PrivacyOverview> DisableFeature(VeyraFeature feature) => new(HttpMethod.Delete, $"privacy/features/{feature}");

	/// <summary>
	/// Records consent.
	/// </summary>
	/// <param name="purpose">What the consent allows.</param>
	/// <param name="body">The version of the text that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PrivacyOverview> GiveConsent(ConsentPurpose purpose, GiveConsentRequest body) => new(HttpMethod.Put, $"privacy/consents/{purpose}", body);

	/// <summary>
	/// Takes a consent back.
	/// </summary>
	/// <param name="purpose">The consent taken back.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PrivacyOverview> WithdrawConsent(ConsentPurpose purpose) => new(HttpMethod.Delete, $"privacy/consents/{purpose}");
	#endregion

	#region Today And Reminders
	/// <summary>
	/// Reads the current day.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<TodayView> Today() => new(HttpMethod.Get, "today");

	/// <summary>
	/// Reads which setup steps are unfinished.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<SetupView> Setup() => new(HttpMethod.Get, "setup");

	/// <summary>
	/// Reads the reminders of the next fourteen days.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<ReminderScheduleView> Reminders() => new(HttpMethod.Get, "reminders?days=14");

	/// <summary>
	/// Reads the notification settings.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<NotificationSettingsView> NotificationSettings() => new(HttpMethod.Get, "notifications/settings");

	/// <summary>
	/// Replaces which reminders are sent and when it stays quiet.
	/// </summary>
	/// <param name="body">All notification settings.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NotificationSettingsView> SaveNotificationSettings(SaveNotificationSettingsRequest body) => new(HttpMethod.Put, "notifications/settings", body);
	#endregion

	#region Sleep And Schedule
	/// <summary>
	/// Reads the sleep profile.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<SleepProfileView> SleepProfile() => new(HttpMethod.Get, "sleep/profile");

	/// <summary>
	/// Replaces the work days, commute and sleep times the plan is made from.
	/// </summary>
	/// <param name="body">The whole sleep profile.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SleepProfileView> SaveSleepProfile(SaveSleepProfileRequest body) => new(HttpMethod.Put, "sleep/profile", body);

	/// <summary>
	/// Asks how much sleep the person needs.
	/// </summary>
	/// <param name="body">The age group, when the person was asked for it.</param>
	/// <returns>The call that answers with a recommendation or the reason why there is none.</returns>
	public static ApiRequest<SleepAdvice> RecommendSleepNeed(RecommendSleepNeedRequest body) => new(HttpMethod.Post, "sleep/recommendation", body);

	/// <summary>
	/// Lists the routine tasks.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<RoutineTaskView>> RoutineTasks() => new(HttpMethod.Get, "routines/tasks");

	/// <summary>
	/// Adds a routine task.
	/// </summary>
	/// <param name="body">The new routine.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<RoutineTaskView> CreateRoutineTask(RoutineTaskRequest body) => new(HttpMethod.Post, "routines/tasks", body);

	/// <summary>
	/// Removes a routine task.
	/// </summary>
	/// <param name="id">The routine to delete.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteRoutineTask(Guid id) => new(HttpMethod.Delete, $"routines/tasks/{id}");

	/// <summary>
	/// Asks for a plan proposal.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<ProposalView> ProposePlan() => new(HttpMethod.Post, "schedule/proposals");

	/// <summary>
	/// Turns a proposed sleep plan into the plan that sets alarms.
	/// </summary>
	/// <param name="id">The proposal.</param>
	/// <param name="body">Whether conflicts are accepted, with the revision that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PlanView> ConfirmProposal(Guid id, ConfirmProposalRequest body) => new(HttpMethod.Post, $"schedule/proposals/{id}/confirm", body);

	/// <summary>
	/// Reads the confirmed plan.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<PlanView> Plan() => new(HttpMethod.Get, "schedule/plan");

	/// <summary>
	/// Reads the approved alarms of the next fourteen days.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<AlarmSchedule> Alarms() => new(HttpMethod.Get, "schedule/alarms");

	/// <summary>
	/// Checks a routine task off or on.
	/// </summary>
	/// <param name="stableId">The planned routine, which keeps its identifier when the plan changes.</param>
	/// <param name="body">What happened and when.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> CompleteOccurrence(Guid stableId, CompletionRequest body) => new(HttpMethod.Post, $"schedule/occurrences/{stableId}/completion", body);
	#endregion

	#region Hydration
	/// <summary>
	/// Reads the water of a day.
	/// </summary>
	/// <param name="date">The day in the home time zone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<HydrationDayView> HydrationDay(DateOnly date) => new(HttpMethod.Get, $"hydration/days/{Iso(date)}");

	/// <summary>
	/// Reads the water totals of a week.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<WaterDayTotal>> HydrationWeek(DateOnly monday) => new(HttpMethod.Get, $"hydration/weeks/{Iso(monday)}");

	/// <summary>
	/// Reads the hydration settings.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<HydrationSettingsView> HydrationSettings() => new(HttpMethod.Get, "hydration/settings");

	/// <summary>
	/// Adds a drink.
	/// </summary>
	/// <param name="body">The amount and the moment it was drunk.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<AddedWater> AddWater(AddWaterRequest body) => new(HttpMethod.Post, "hydration/entries", body);

	/// <summary>
	/// Removes a drink.
	/// </summary>
	/// <param name="id">The water entry to undo.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteWater(Guid id) => new(HttpMethod.Delete, $"hydration/entries/{id}");
	#endregion

	#region Meals
	/// <summary>
	/// Reads the meal plan of a week.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> MealPlan(DateOnly monday) => new(HttpMethod.Get, $"meals/plans/{Iso(monday)}");

	/// <summary>
	/// Asks for a meal proposal.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <param name="body">The days to fill and the version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> ProposeMealPlan(DateOnly monday, ProposeMealPlanRequest body) => new(HttpMethod.Post, $"meals/plans/{Iso(monday)}/proposals", body);

	/// <summary>
	/// Confirms a meal proposal.
	/// </summary>
	/// <param name="id">The proposed plan.</param>
	/// <param name="body">The revision that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> ConfirmMealPlan(Guid id, ConfirmMealPlanRequest body) => new(HttpMethod.Post, $"meals/proposals/{id}/confirm", body);

	/// <summary>
	/// Lists other meals for a slot.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <param name="stableId">The meal to find other recipes for.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<MealSlotView>> MealAlternatives(DateOnly monday, Guid stableId) => new(HttpMethod.Get, $"meals/plans/{Iso(monday)}/slots/{stableId}/alternatives");

	/// <summary>
	/// Puts another recipe in a meal slot.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <param name="stableId">The meal to change.</param>
	/// <param name="body">The chosen recipe and the revision that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> SwapMeal(DateOnly monday, Guid stableId, SwapMealRequest body) => new(HttpMethod.Post, $"meals/plans/{Iso(monday)}/slots/{stableId}/swap", body);

	/// <summary>
	/// Keeps a meal when the week is planned again.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <param name="stableId">The meal to keep.</param>
	/// <param name="body">The revision that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> LockMeal(DateOnly monday, Guid stableId, MealRevisionRequest body) => new(HttpMethod.Put, $"meals/plans/{Iso(monday)}/slots/{stableId}/lock", body);

	/// <summary>
	/// Lets a new plan change the meal again.
	/// </summary>
	/// <param name="monday">The Monday that starts the week.</param>
	/// <param name="stableId">The meal to release.</param>
	/// <param name="expectedRevision">The revision that was read, so a newer plan is not changed by accident.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> UnlockMeal(DateOnly monday, Guid stableId, int expectedRevision) => new(HttpMethod.Delete, $"meals/plans/{Iso(monday)}/slots/{stableId}/lock?expectedRevision={expectedRevision.ToString(CultureInfo.InvariantCulture)}");

	/// <summary>
	/// Reads a recipe.
	/// </summary>
	/// <param name="id">The recipe to read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<RecipeView> Recipe(Guid id) => new(HttpMethod.Get, $"recipes/{id}");
	#endregion

	#region Food Log
	/// <summary>
	/// Reads what was eaten on a day.
	/// </summary>
	/// <param name="date">The day in the home time zone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<DaySummaryView> FoodDay(DateOnly date) => new(HttpMethod.Get, $"tracking/days/{Iso(date)}");

	/// <summary>
	/// Searches foods and recipes.
	/// </summary>
	/// <param name="term">The words to look for, escaped into the query.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodSearchView> SearchFoods(string term) => new(HttpMethod.Get, $"tracking/foods/search?term={Uri.EscapeDataString(term)}&page=1&pageSize=20");

	/// <summary>
	/// Finds a food by barcode.
	/// </summary>
	/// <param name="barcode">The digits printed under the bars.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodItemView> FoodByBarcode(string barcode) => new(HttpMethod.Get, $"tracking/foods/barcodes/{Uri.EscapeDataString(barcode)}");

	/// <summary>
	/// Records something eaten.
	/// </summary>
	/// <param name="body">What was eaten, how much and when.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodEntryView> LogFood(LogFoodRequest body) => new(HttpMethod.Post, "tracking/entries", body);

	/// <summary>
	/// Removes a food entry.
	/// </summary>
	/// <param name="id">The food entry to delete.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteFoodEntry(Guid id) => new(HttpMethod.Delete, $"tracking/entries/{id}");
	#endregion

	#region Shopping And Pantry
	/// <summary>
	/// Reads the open shopping list.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> CurrentList() => new(HttpMethod.Get, "shopping/lists/current");

	/// <summary>
	/// Creates a shopping list.
	/// </summary>
	/// <param name="body">The first and last day the list covers.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> CreateList(CreateShoppingListRequest body) => new(HttpMethod.Post, "shopping/lists", body);

	/// <summary>
	/// Adds something to buy that the plan did not ask for.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="body">The item, amount and section.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> AddListLine(Guid id, AddShoppingLineRequest body) => new(HttpMethod.Post, $"shopping/lists/{id}/lines", body);

	/// <summary>
	/// Checks an item off or on.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="stableId">The line, which keeps its identifier when the list is made again.</param>
	/// <param name="body">Whether it is bought, and at what price.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> CheckListLine(Guid id, Guid stableId, CheckShoppingLineRequest body) => new(HttpMethod.Post, $"shopping/lists/{id}/lines/{stableId}/check", body);

	/// <summary>
	/// Compares the basket across shops.
	/// </summary>
	/// <param name="id">The shopping list to price.</param>
	/// <param name="channel">Whether to price for the shop, pickup or delivery.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<BasketComparison> CompareList(Guid id, SalesChannel channel) => new(HttpMethod.Get, $"shopping/lists/{id}/comparison?channel={channel}");

	/// <summary>
	/// Records a finished shopping trip.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="body">What was bought and the version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> CompleteTrip(Guid id, CompleteShoppingTripRequest body) => new(HttpMethod.Post, $"shopping/lists/{id}/completion", body);

	/// <summary>
	/// Records a skipped shopping trip.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="body">The version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SkippedTripView> SkipTrip(Guid id, ShoppingVersionRequest body) => new(HttpMethod.Post, $"shopping/lists/{id}/skip", body);

	/// <summary>
	/// The cache key of the shops the person chose, kept so they can be shown by name; it is not a call.
	/// </summary>
	public const string ChosenStoresKey = "retail/stores/chosen";

	/// <summary>
	/// The cache key of the time until which the setup card of Today stays away; it is not a path of the server.
	/// </summary>
	public const string SetupSnoozeKey = "device/setup-snooze";

	/// <summary>
	/// Lists the shops around a position. Read it without the cache: the path holds where the person is.
	/// </summary>
	/// <param name="latitude">The latitude in degrees.</param>
	/// <param name="longitude">The longitude in degrees.</param>
	/// <param name="radiusKm">How far to look, from 1 to 50 km.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<StoreSearchView> StoresNear(double latitude, double longitude, int radiusKm) =>
		new(HttpMethod.Get, string.Create(CultureInfo.InvariantCulture, $"retail/stores?latitude={latitude:0.00}&longitude={longitude:0.00}&radiusKm={radiusKm}"));

	/// <summary>
	/// Lists the shops matching a text, for a person who shares no position. The server takes a text or a position, not both.
	/// </summary>
	/// <param name="search">Words of a name, a municipality or a postcode, in any order, at least two characters.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<StoreSearchView> StoresMatching(string search) =>
		new(HttpMethod.Get, $"retail/stores?search={Uri.EscapeDataString(search)}");

	/// <summary>
	/// Records food that is at home.
	/// </summary>
	/// <param name="body">The product, amount, storage and use-by date.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PantryItemView> AddPantryItem(SavePantryItemRequest body) => new(HttpMethod.Post, "pantry/items", body);

	/// <summary>
	/// Removes a pantry item.
	/// </summary>
	/// <param name="id">The pantry item to remove.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeletePantryItem(Guid id) => new(HttpMethod.Delete, $"pantry/items/{id}");

	/// <summary>
	/// Changes the quantity of a pantry item.
	/// </summary>
	/// <param name="id">The pantry item.</param>
	/// <param name="body">The new quantity and why it changed.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PantryItemView> AdjustPantryItem(Guid id, AdjustPantryItemRequest body) => new(HttpMethod.Post, $"pantry/items/{id}/adjustments", body);
	#endregion

	#region Health
	/// <summary>
	/// Reads the health profile.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<HealthProfileView> HealthProfile() => new(HttpMethod.Get, "health/profile");

	/// <summary>
	/// Replaces what energy targets are worked out from.
	/// </summary>
	/// <param name="body">The whole health profile.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<HealthProfileView> SaveHealthProfile(SaveHealthProfileRequest body) => new(HttpMethod.Put, "health/profile", body);

	/// <summary>
	/// Lists weighings.
	/// </summary>
	/// <param name="from">The first day of the period.</param>
	/// <param name="to">The to.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<WeightView>> Weights(DateOnly from, DateOnly to) => new(HttpMethod.Get, $"health/weights?from={Iso(from)}&to={Iso(to)}");

	/// <summary>
	/// Records a weighing.
	/// </summary>
	/// <param name="body">The weight and when it was measured.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<WeightView> LogWeight(LogWeightRequest body) => new(HttpMethod.Post, "health/weights", body);

	/// <summary>
	/// Removes a weighing.
	/// </summary>
	/// <param name="id">The weighing to delete.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteWeight(Guid id) => new(HttpMethod.Delete, $"health/weights/{id}");

	/// <summary>
	/// Reads the weight goal.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<WeightGoalView> WeightGoal() => new(HttpMethod.Get, "health/goal");

	/// <summary>
	/// Sets whether to lose, keep or gain weight and how fast.
	/// </summary>
	/// <param name="body">The goal.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<WeightGoalView> SaveWeightGoal(SaveWeightGoalRequest body) => new(HttpMethod.Put, "health/goal", body);

	/// <summary>
	/// Reads the body mass index.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<BmiView> Bmi() => new(HttpMethod.Get, "health/bmi");

	/// <summary>
	/// Reads the targets in force.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<TargetView> CurrentTarget() => new(HttpMethod.Get, "health/targets/current");

	/// <summary>
	/// Asks for new targets.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<TargetProposalView> ProposeTarget() => new(HttpMethod.Post, "health/targets/proposals");

	/// <summary>
	/// Accepts proposed targets.
	/// </summary>
	/// <param name="id">The proposed target to take into use.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<TargetView> ConfirmTarget(Guid id) => new(HttpMethod.Post, $"health/targets/proposals/{id}/confirm");

	/// <summary>
	/// Rejects proposed targets.
	/// </summary>
	/// <param name="id">The proposed target to turn down.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> RejectTarget(Guid id) => new(HttpMethod.Post, $"health/targets/proposals/{id}/rejection");

	/// <summary>
	/// Sends records read from Health Connect.
	/// </summary>
	/// <param name="body">The weighings, sessions and steps read from the phone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ImportTally> ImportHealth(HealthBatch body) => new(HttpMethod.Post, "health-connect/imports", body);
	#endregion

	#region Activity And Supplements
	/// <summary>
	/// Reads the activity of a day.
	/// </summary>
	/// <param name="date">The day in the home time zone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ActivityDayView> ActivityDay(DateOnly date) => new(HttpMethod.Get, $"activity/days/{Iso(date)}");

	/// <summary>
	/// Plans a weekly activity.
	/// </summary>
	/// <param name="body">The weekday, time and sport to repeat.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ActivityPlanView> CreateActivityPlan(ActivitySlotRequest body) => new(HttpMethod.Post, "activity/plans", body);

	/// <summary>
	/// Removes a planned activity.
	/// </summary>
	/// <param name="id">The weekly plan to stop.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteActivityPlan(Guid id) => new(HttpMethod.Delete, $"activity/plans/{id}");

	/// <summary>
	/// Records a workout.
	/// </summary>
	/// <param name="body">The sport, start and duration that were done.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SessionView> LogSession(LogSessionRequest body) => new(HttpMethod.Post, "activity/sessions", body);

	/// <summary>
	/// Lists the activities done in a period of at most 92 days.
	/// </summary>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <returns>The request.</returns>
	public static ApiRequest<IReadOnlyList<SessionView>> Sessions(DateOnly first, DateOnly last) => new(HttpMethod.Get, $"activity/sessions?from={Iso(first)}&to={Iso(last)}");

	/// <summary>
	/// Reads the gym exercises and ready workouts to choose from.
	/// </summary>
	/// <returns>The request.</returns>
	public static ApiRequest<ExerciseListView> GymExercises() => new(HttpMethod.Get, "activity/exercises");

	/// <summary>
	/// Reads the last workouts and the last time of each exercise.
	/// </summary>
	/// <returns>The request.</returns>
	public static ApiRequest<GymHistoryView> GymHistory() => new(HttpMethod.Get, "activity/gym-history");

	/// <summary>
	/// Lists the saved gym routines.
	/// </summary>
	/// <returns>The request.</returns>
	public static ApiRequest<IReadOnlyList<GymRoutineView>> GymRoutines() => new(HttpMethod.Get, "activity/gym-routines");

	/// <summary>
	/// Saves a new gym routine.
	/// </summary>
	/// <param name="body">The name, note and exercises.</param>
	/// <returns>The request.</returns>
	public static ApiRequest<GymRoutineView> CreateGymRoutine(GymRoutineRequest body) => new(HttpMethod.Post, "activity/gym-routines", body);

	/// <summary>
	/// Replaces a gym routine.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <param name="body">The whole routine and the version it was read with.</param>
	/// <returns>The request.</returns>
	public static ApiRequest<GymRoutineView> UpdateGymRoutine(Guid id, UpdateGymRoutineRequest body) => new(HttpMethod.Put, $"activity/gym-routines/{id}", body);

	/// <summary>
	/// Deletes a gym routine; its workouts stay.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <returns>The request.</returns>
	public static ApiRequest<NoContent> DeleteGymRoutine(Guid id) => new(HttpMethod.Delete, $"activity/gym-routines/{id}");

	/// <summary>
	/// Lists supplements and medicines.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<SupplementView>> Supplements() => new(HttpMethod.Get, "supplements");

	/// <summary>
	/// Adds a supplement or medicine.
	/// </summary>
	/// <param name="body">The new supplement and its schedule.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SupplementView> CreateSupplement(SupplementRequest body) => new(HttpMethod.Post, "supplements", body);

	/// <summary>
	/// Replaces a supplement, its schedule and its reminder choice.
	/// </summary>
	/// <param name="id">The supplement.</param>
	/// <param name="body">The whole supplement and the version it was read with.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SupplementView> UpdateSupplement(Guid id, UpdateSupplementRequest body) => new(HttpMethod.Put, $"supplements/{id}", body);

	/// <summary>
	/// Removes a supplement or medicine.
	/// </summary>
	/// <param name="id">The supplement to delete.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteSupplement(Guid id) => new(HttpMethod.Delete, $"supplements/{id}");

	/// <summary>
	/// Lists the doses of a day.
	/// </summary>
	/// <param name="date">The day in the home time zone.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<PlannedDoseView>> Doses(DateOnly date) => new(HttpMethod.Get, $"supplements/days/{Iso(date)}");

	/// <summary>
	/// Records what happened to a dose.
	/// </summary>
	/// <param name="id">The supplement.</param>
	/// <param name="date">The day of the dose in the home time zone.</param>
	/// <param name="slot">The scheduled time of the dose.</param>
	/// <param name="body">Taken or skipped.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> MarkDose(Guid id, DateOnly date, TimeOnly slot, MarkDoseRequest body) => new(HttpMethod.Put, $"supplements/{id}/doses/{Iso(date)}/{Clock(slot)}", body);
	#endregion

	#region Screen Calls
	/// <summary>
	/// Changes the amount or product of a shopping line.
	/// </summary>
	/// <param name="listId">The shopping list.</param>
	/// <param name="stableId">The line.</param>
	/// <param name="body">The new amount or product and the version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> EditListLine(Guid listId, Guid stableId, EditShoppingLineRequest body) =>
		new(HttpMethod.Put, $"shopping/lists/{listId}/lines/{stableId}", body);

	/// <summary>
	/// Buys a substitute instead of what a line asks for.
	/// </summary>
	/// <param name="listId">The shopping list.</param>
	/// <param name="stableId">The line.</param>
	/// <param name="body">The substitute and the version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> ReplaceListLine(Guid listId, Guid stableId, ReplaceShoppingLineRequest body) =>
		new(HttpMethod.Post, $"shopping/lists/{listId}/lines/{stableId}/replacement", body);

	/// <summary>
	/// Moves a missed activity to the suggested day.
	/// </summary>
	/// <param name="planId">The weekly plan that was missed.</param>
	/// <param name="body">The suggestion as it was shown.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ActivityPlanView> AcceptReschedule(Guid planId, AcceptRescheduleRequest body) => new(HttpMethod.Post, $"activity/plans/{planId}/reschedule", body);

	/// <summary>
	/// Reads known ingredients, to name them. Unknown ones are left out of the answer.
	/// </summary>
	/// <param name="ids">From one to <see cref="MaximumIngredientIds"/> identifiers.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<IngredientSummaryView>> IngredientsById(IEnumerable<Guid> ids) =>
		new(HttpMethod.Get, "ingredients/by-id?" + string.Join('&', ids.Select(id => $"id={id}")));

	/// <summary>
	/// Changes how much of a logged food was eaten.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="body">The new quantity and the version it was read with.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodEntryView> UpdateFoodEntry(Guid id, UpdateFoodEntryRequest body) => new(HttpMethod.Put, $"tracking/entries/{id}", body);

	/// <summary>
	/// Changes a task.
	/// </summary>
	/// <param name="id">The identifier of the routine task to change.</param>
	/// <param name="body">The new values.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<RoutineTaskView> UpdateRoutineTask(Guid id, RoutineTaskRequest body) => new(HttpMethod.Put, $"routines/tasks/{id}", body);

	/// <summary>
	/// Orders the tasks.
	/// </summary>
	/// <param name="body">The tasks in their new order.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<RoutineTaskView>> ReorderRoutineTasks(ReorderRoutineTasksRequest body) => new(HttpMethod.Put, "routines/tasks/order", body);

	/// <summary>
	/// Reads the plan of one day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PlanDayView> PlanDay(DateOnly date) => new(HttpMethod.Get, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"schedule/days/{date:yyyy-MM-dd}"));

	/// <summary>
	/// Asks what a late morning still allows.
	/// </summary>
	/// <param name="body">The day and the minutes.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<LateMorning> RunningLate(RunningLateRequest body) => new(HttpMethod.Post, "schedule/running-late", body);

	/// <summary>
	/// Asks what going to bed now costs.
	/// </summary>
	/// <param name="at">The moment.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<LateNight> LateNight(DateTimeOffset at) =>
		new(HttpMethod.Get, "schedule/late-night?at=" + Uri.EscapeDataString(at.UtcDateTime.ToString("O", System.Globalization.CultureInfo.InvariantCulture)));

	/// <summary>
	/// Lists the nights between two dates.
	/// </summary>
	/// <param name="from">The first date.</param>
	/// <param name="to">The last date.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<SleepLogView>> SleepLogs(DateOnly from, DateOnly to) =>
		new(HttpMethod.Get, $"sleep/logs?from={Iso(from)}&to={Iso(to)}");

	/// <summary>
	/// Records a night.
	/// </summary>
	/// <param name="body">The night.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SleepLogView> LogSleep(LogSleepRequest body) => new(HttpMethod.Post, "sleep/logs", body);

	/// <summary>
	/// Removes a night.
	/// </summary>
	/// <param name="id">The log.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteSleepLog(Guid id) => new(HttpMethod.Delete, $"sleep/logs/{id}");

	/// <summary>
	/// Compares a week with the one before it.
	/// </summary>
	/// <param name="monday">The first day of the week.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<SleepWeek> SleepWeek(DateOnly monday) => new(HttpMethod.Get, $"sleep/weeks/{Iso(monday)}");

	/// <summary>
	/// Lists the overridden days between two dates.
	/// </summary>
	/// <param name="from">The first date.</param>
	/// <param name="to">The last date.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<DayOverrideView>> DayOverrides(DateOnly from, DateOnly to) =>
		new(HttpMethod.Get, $"schedule/overrides?from={Iso(from)}&to={Iso(to)}");

	/// <summary>
	/// Sets the override of a day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="body">The override.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<DayOverrideView> SaveOverride(DateOnly date, DayOverrideRequest body) =>
		new(HttpMethod.Put, $"schedule/overrides/{Iso(date)}", body);

	/// <summary>
	/// Removes the override of a day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteOverride(DateOnly date) => new(HttpMethod.Delete, $"schedule/overrides/{Iso(date)}");

	/// <summary>
	/// Lists the public holidays of a year.
	/// </summary>
	/// <param name="year">The calendar year.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<PublicHoliday>> Holidays(int year) =>
		new(HttpMethod.Get, "schedule/holidays?year=" + year.ToString(CultureInfo.InvariantCulture));

	/// <summary>
	/// Lists what was logged recently.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<FoodEntryView>> RecentFood() => new(HttpMethod.Get, "tracking/recent");

	/// <summary>
	/// Copies the entries of another day.
	/// </summary>
	/// <param name="date">The day to copy to.</param>
	/// <param name="body">What to copy.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<CopiedDayView> CopyFoodDay(DateOnly date, CopyFoodDayRequest body) =>
		new(HttpMethod.Post, "tracking/days/" + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "/copies", body);

	/// <summary>
	/// Reads the totals of a week.
	/// </summary>
	/// <param name="monday">The first day of the week.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodWeekView> FoodWeek(DateOnly monday) =>
		new(HttpMethod.Get, "tracking/weeks/" + monday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

	/// <summary>
	/// Lists the person's own foods.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<PageResultOfFoodRecordView> OwnFoods() => new(HttpMethod.Get, Paged("me/custom-foods"));

	/// <summary>
	/// Adds or changes an own food.
	/// </summary>
	/// <param name="id">The food to change, or null for a new one.</param>
	/// <param name="body">The food.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodRecordView> SaveOwnFood(Guid? id, SaveFoodRequest body) =>
		id is { } known ? new(HttpMethod.Put, $"me/custom-foods/{known}", body) : new(HttpMethod.Post, "me/custom-foods", body);

	/// <summary>
	/// Removes an own food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteOwnFood(Guid id) => new(HttpMethod.Delete, $"me/custom-foods/{id}");

	/// <summary>
	/// Looks up what is known about a barcode, to fill in a new own food.
	/// </summary>
	/// <param name="barcode">The digits printed under the bars.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<FoodDetails> PrefillOwnFood(string barcode) =>
		new(HttpMethod.Get, "me/custom-foods/prefill?barcode=" + Uri.EscapeDataString(barcode));

	/// <summary>
	/// Lists the person's own recipes.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<PageResultOfRecipeRecordView> OwnRecipes() => new(HttpMethod.Get, Paged("me/custom-recipes"));

	/// <summary>
	/// Adds or changes an own recipe.
	/// </summary>
	/// <param name="id">The recipe to change, or null for a new one.</param>
	/// <param name="body">The recipe.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<RecipeRecordView> SaveOwnRecipe(Guid? id, SaveRecipeRequest body) =>
		id is { } known ? new(HttpMethod.Put, $"me/custom-recipes/{known}", body) : new(HttpMethod.Post, "me/custom-recipes", body);

	/// <summary>
	/// Removes an own recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteOwnRecipe(Guid id) => new(HttpMethod.Delete, $"me/custom-recipes/{id}");

	/// <summary>
	/// Searches the ingredients of the catalogue.
	/// </summary>
	/// <param name="term">What to look for.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PageResultOfIngredientSummaryView> Ingredients(string term) =>
		new(HttpMethod.Get, Paged("ingredients") + "&search=" + Uri.EscapeDataString(term));

	/// <summary>
	/// Says whether a meal is cooked, eaten out or skipped.
	/// </summary>
	/// <param name="monday">The week.</param>
	/// <param name="stableId">The slot.</param>
	/// <param name="body">The attendance.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPlanView> MealAttendance(DateOnly monday, Guid stableId, MealAttendanceRequest body) =>
		new(HttpMethod.Put, $"meals/plans/{monday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}/slots/{stableId}/eating-out", body);

	/// <summary>
	/// Replaces the ingredients that cannot be had.
	/// </summary>
	/// <param name="body">The whole list.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<UnavailableIngredientsView> UnavailableIngredients(UnavailableIngredientsRequest body) =>
		new(HttpMethod.Put, "meals/unavailable-ingredients", body);

	/// <summary>
	/// Reads the meal preferences, which hold the unavailable ingredients.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPreferencesView> MealPreferences() => new(HttpMethod.Get, "meals/preferences");

	/// <summary>
	/// Replaces the meal preferences, allergies included.
	/// </summary>
	/// <param name="body">All preferences and the version they were read with.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<MealPreferencesView> SaveMealPreferences(SaveMealPreferencesRequest body) => new(HttpMethod.Put, "meals/preferences", body);

	/// <summary>
	/// Lists the weekly plans.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<ActivityPlanView>> ActivityPlans() => new(HttpMethod.Get, "activity/plans");

	/// <summary>
	/// Changes a plan.
	/// </summary>
	/// <param name="id">The plan.</param>
	/// <param name="body">The new values.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ActivityPlanView> UpdateActivityPlan(Guid id, UpdateActivityPlanRequest body) => new(HttpMethod.Put, $"activity/plans/{id}", body);

	/// <summary>
	/// Puts activity on hold so that no activity reminders are sent.
	/// </summary>
	/// <param name="body">The reason and the days.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PauseView> PauseActivity(StartPauseRequest body) => new(HttpMethod.Post, "activity/pauses", body);

	/// <summary>
	/// Ends the pause.
	/// </summary>
	/// <param name="body">The last paused day.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PauseView> ResumeActivity(EndPauseRequest body) => new(HttpMethod.Post, "activity/pauses/end", body);

	/// <summary>
	/// Reads the check-ins.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<CheckInView> CheckIns() => new(HttpMethod.Get, "health/check-ins");

	/// <summary>
	/// Saves how often and about what to check in.
	/// </summary>
	/// <param name="body">The preference.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<CheckInView> SaveCheckInPreference(SaveCheckInPreferenceRequest body) =>
		new(HttpMethod.Put, "health/check-ins/preference", body);

	/// <summary>
	/// Answers one topic.
	/// </summary>
	/// <param name="body">The answer.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<CheckInView> AnswerCheckIn(AnswerCheckInRequest body) => new(HttpMethod.Post, "health/check-ins/answer", body);

	/// <summary>
	/// Lists the recorded guidance.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<GuidanceView>> Guidance() => new(HttpMethod.Get, "health/guidance");

	/// <summary>
	/// Lists what guidance can leave out of meals.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<GuidanceExclusionEntry>> GuidanceExclusions() => new(HttpMethod.Get, "health/guidance/exclusions");

	/// <summary>
	/// Records new guidance.
	/// </summary>
	/// <param name="body">The guidance.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<GuidanceView> CreateGuidance(GuidanceRequest body) => new(HttpMethod.Post, "health/guidance", body);

	/// <summary>
	/// Stores a new revision of a guidance, which counts only after it is applied.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <param name="body">The new content.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<GuidanceView> ReviseGuidance(Guid id, ReviseGuidanceRequest body) => new(HttpMethod.Put, $"health/guidance/{id}", body);

	/// <summary>
	/// Shows what guidance would change.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<GuidancePreview> PreviewGuidance(Guid id) => new(HttpMethod.Post, $"health/guidance/{id}/preview");

	/// <summary>
	/// Applies guidance.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<GuidanceView> ApplyGuidance(Guid id) => new(HttpMethod.Post, $"health/guidance/{id}/application");

	/// <summary>
	/// Stops following a guidance.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<GuidanceView> EndGuidance(Guid id) => new(HttpMethod.Post, $"health/guidance/{id}/end");

	/// <summary>
	/// Reads the trend of the weight.
	/// </summary>
	/// <param name="from">The first date.</param>
	/// <param name="to">The last date.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<IReadOnlyList<WeightTrendPoint>> WeightTrend(DateOnly from, DateOnly to) => new(
		HttpMethod.Get,
		string.Create(System.Globalization.CultureInfo.InvariantCulture, $"health/weights/trend?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}"));

	/// <summary>
	/// Reads a suggested change of the targets.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<TargetSuggestionView> TargetSuggestion() => new(HttpMethod.Get, "health/targets/suggestion");

	/// <summary>
	/// Removes a line from a list.
	/// </summary>
	/// <param name="listId">The shopping list.</param>
	/// <param name="stableId">The line.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<NoContent> DeleteListLine(Guid listId, Guid stableId) => new(HttpMethod.Delete, $"shopping/lists/{listId}/lines/{stableId}");

	/// <summary>
	/// Rebuilds a list from the meals and the stock.
	/// </summary>
	/// <param name="listId">The shopping list.</param>
	/// <param name="body">The version that was read.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingListView> RegenerateList(Guid listId, ShoppingVersionRequest body) =>
		new(HttpMethod.Post, $"shopping/lists/{listId}/regeneration", body);

	/// <summary>
	/// Reads when to go shopping.
	/// </summary>
	/// <param name="listId">The shopping list.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<TripSuggestion> ListTrip(Guid listId) => new(HttpMethod.Get, $"shopping/lists/{listId}/trip");

	/// <summary>
	/// Reads the shopping preferences.
	/// </summary>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingPreferencesView> ShoppingPreferences() => new(HttpMethod.Get, "shopping/preferences");

	/// <summary>
	/// Replaces the shopping day, stores and reminders.
	/// </summary>
	/// <param name="body">The preferences.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<ShoppingPreferencesView> SaveShoppingPreferences(SaveShoppingPreferencesRequest body) =>
		new(HttpMethod.Put, "shopping/preferences", body);

	/// <summary>
	/// Reads one page of the pantry.
	/// </summary>
	/// <param name="page">The page, from one.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PageResultOfPantryItemView> PantryPage(int page) => new(
		HttpMethod.Get,
		string.Create(CultureInfo.InvariantCulture, $"pantry/items?page={page}&pageSize={PantryPageSize}"));

	/// <summary>
	/// Changes a pantry item.
	/// </summary>
	/// <param name="id">The item.</param>
	/// <param name="body">The new values.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<PantryItemView> UpdatePantryItem(Guid id, SavePantryItemRequest body) => new(HttpMethod.Put, $"pantry/items/{id}", body);

	/// <summary>
	/// Reads the water of a day, counted as a hot day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<HydrationDayView> HotHydrationDay(DateOnly date) => new(HttpMethod.Get, $"hydration/days/{Iso(date)}?isHot=true");

	/// <summary>
	/// Replaces the quick amounts, quiet times and own target.
	/// </summary>
	/// <param name="body">The settings.</param>
	/// <returns>The call.</returns>
	public static ApiRequest<HydrationSettingsView> SaveHydrationSettings(SaveHydrationSettingsRequest body) => new(HttpMethod.Put, "hydration/settings", body);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Asks for the first page of a list.
	/// </summary>
	/// <param name="path">The list.</param>
	/// <returns>The path with its page.</returns>
	private static string Paged(string path) => path + "?page=1&pageSize=" + PageSize.ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// Tells whether it iso.
	/// </summary>
	/// <param name="date">The day to write into a path.</param>
	/// <returns>The date as <c>yyyy-MM-dd</c>.</returns>
	private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Writes a time of day as <c>HH:mm:ss</c> for a path.
	/// </summary>
	/// <param name="time">The time of day to write into a path.</param>
	/// <returns>The time as <c>HH:mm:ss</c>.</returns>
	private static string Clock(TimeOnly time) => time.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
	#endregion
}
