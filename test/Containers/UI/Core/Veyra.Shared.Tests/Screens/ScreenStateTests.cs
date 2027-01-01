namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the loading, empty, offline and error states of every screen that reads from the server.
/// </summary>
public sealed class ScreenStateTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The day of the checks.
	/// </summary>
	private static readonly DateOnly Date = new(2026, 12, 29);

	/// <summary>
	/// For each screen one value its first read returns, and what it shows when the server has nothing.
	/// </summary>
	private static readonly Dictionary<Type, (Type Answer, object Value, string EmptyMarker)> Samples = new()
	{
		[typeof(SetupFeatures)] = Sample(new PrivacyOverview([], [], 1), "button.vy-next"),
		[typeof(Setup)] = Sample(new SetupView([]), "a.vy-button-link"),
		[typeof(Today)] = Sample(new TodayView(Date, null, null, null, null, null, null, null, null, null), "p.vy-empty"),
		[typeof(Sleep)] = Sample(new SleepProfileView(1, new SleepSettings([], CommuteMode.Car, 30, 10, 10, 480, 15, 30, 10, 10, null, null, null)), "button.vy-propose"),
		[typeof(Routines)] = Sample<IReadOnlyList<RoutineTaskView>>([], "p.vy-empty"),
		[typeof(Checklist)] = Sample(
			new PlanDayView(1, new DayPlan(Date, null, null, ClockChange.None, null, null, null, null, 0, 0, 0, [], [], [], []), null, []), "p.vy-empty"),
		[typeof(SleepLog)] = Sample<IReadOnlyList<SleepLogView>>([], "p.vy-empty"),
		[typeof(DayOverrides)] = Sample<IReadOnlyList<DayOverrideView>>([], "p.vy-empty"),
		[typeof(Alarms)] = Sample(new AlarmSchedule(0, []), "p.vy-empty"),
		[typeof(Water)] = Sample(new HydrationDayView(Date, new HydrationTarget(2000, false, "p1", true), 0, 2000, [], []), "p.vy-empty"),
		[typeof(MealPreferences)] = Sample(
			new MealPreferencesView(new MealPreferenceDetails([], [], [], [], null, 45, 90, [], 1, [MealKind.Dinner], [], 2, false, DayOfWeek.Sunday), [], 1),
			"button.vy-save-meal-preferences"),
		[typeof(Meals)] = Sample(new MealPlanView(Guid.NewGuid(), Date, 1, 1, MealPlanStatus.Active, "p1", true, [], [], null, null), "p.vy-empty"),
		[typeof(FoodLog)] = Sample(new DaySummaryView(Date, [], new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), null, null, null, null, [], false), "p.vy-empty"),
		[typeof(OwnFoods)] = Sample(new PageResultOfFoodRecordView([], 1, 50, 0), "p.vy-empty"),
		[typeof(OwnRecipes)] = Sample(new PageResultOfRecipeRecordView([], 1, 50, 0), "p.vy-empty"),
		[typeof(Shopping)] = Sample(new ShoppingListView(Guid.NewGuid(), Date, Date, 1, 1, ShoppingListStatus.Open, null, []), "p.vy-empty"),
		[typeof(ShoppingPreferences)] = Sample(
			new ShoppingPreferencesView(new ShoppingPreferenceDetails(DayOfWeek.Friday, new TimeOnly(18, 0), [], SalesChannel.Shelf, false, new TimeOnly(19, 0), false, true), 1),
			"button.vy-save-preferences"),
		[typeof(Pantry)] = Sample(new PageResultOfPantryItemView([], 1, 100, 0), "p.vy-empty"),
		[typeof(Health)] = Sample(new HealthProfileView(new DateOnly(1990, 1, 1), FormulaReference.Unspecified, 170, ActivityLevel.Light, null, [], 1), "button.vy-save-profile"),
		[typeof(CheckIns)] = Sample(new CheckInView(false, 12, [], null, false, []), "p.vy-empty"),
		[typeof(Guidance)] = Sample<IReadOnlyList<GuidanceView>>([], "p.vy-empty"),
		[typeof(Activity)] = Sample(new ActivityDayView(Date, [], [], null, null, null, null), "p.vy-empty"),
		[typeof(Supplements)] = Sample<IReadOnlyList<SupplementView>>([], "p.vy-empty"),
		[typeof(Profile)] = Sample(new AccountProfile(Guid.NewGuid(), AppLanguage.English, "Europe/Brussels", DateTimeOffset.UnixEpoch, 1), "button.vy-save-name"),
		[typeof(Settings)] = Sample(new AccountProfile(Guid.NewGuid(), AppLanguage.English, "Europe/Brussels", DateTimeOffset.UnixEpoch, 1), "button.vy-export"),
	};
	#endregion

	#region Properties
	/// <summary>
	/// Gets every screen that reads from the server.
	/// </summary>
	public static TheoryData<Type> Screens => [.. Samples.Keys];
	#endregion

	#region Tests
	/// <summary>
	/// While the server has not answered, a screen says that it loads.
	/// </summary>
	/// <param name="screen">The page component under test.</param>
	[Theory]
	[MemberData(nameof(Screens))]
	public void Screen_NoAnswerYet_ShowsLoading(Type screen)
	{
		UseFakes();
		Api.IsSilent = true;

		var rendered = RenderScreen(screen);

		Assert.Contains("Loading", rendered.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// When the server has nothing, a screen shows its empty state or its form, and no error to retry.
	/// </summary>
	/// <param name="screen">The page component under test.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[MemberData(nameof(Screens))]
	public async Task Screen_NothingFound_ShowsEmpty(Type screen)
	{
		UseFakes();

		var rendered = RenderScreen(screen);

		await rendered.WaitForElementAsync(Samples[screen].EmptyMarker);
		Assert.DoesNotContain("Try again", rendered.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Without a connection a screen shows what it saved before; the alarms screen keeps working from the phone.
	/// </summary>
	/// <param name="screen">The page component under test.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[MemberData(nameof(Screens))]
	public async Task Screen_OfflineAfterARead_ShowsSavedCopy(Type screen)
	{
		UseFakes();
		var sample = Samples[screen];
		Api.Answers[sample.Answer] = sample.Value;
		var first = RenderScreen(screen);
		await first.WaitForAssertionAsync(() => Assert.DoesNotContain("aria-busy=\"true\"", first.Markup, StringComparison.OrdinalIgnoreCase));
		Api.Failure = ApiError.Unreachable();

		var second = RenderScreen(screen);

		var expected = screen == typeof(Alarms) ? "vy-test" : "saved copy";
		await second.WaitForAssertionAsync(() => Assert.Contains(expected, second.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// Without a connection and nothing saved, a screen says why; the alarms screen keeps working from the phone.
	/// </summary>
	/// <param name="screen">The page component under test.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[MemberData(nameof(Screens))]
	public async Task Screen_UnreachableWithoutCopy_ShowsError(Type screen)
	{
		UseFakes();
		Api.Failure = ApiError.Unreachable();

		var rendered = RenderScreen(screen);

		var expected = screen == typeof(Alarms) ? "vy-test" : "not reachable";
		await rendered.WaitForAssertionAsync(() => Assert.Contains(expected, rendered.Markup, StringComparison.Ordinal));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Describes the sample of one screen.
	/// </summary>
	/// <typeparam name="TValue">What the first read returns.</typeparam>
	/// <param name="value">The value.</param>
	/// <param name="emptyMarker">What the screen shows when the server has nothing.</param>
	/// <returns>The sample.</returns>
	private static (Type Answer, object Value, string EmptyMarker) Sample<TValue>(TValue value, string emptyMarker)
		where TValue : class => (typeof(TValue), value, emptyMarker);

	/// <summary>
	/// Renders a screen by its type.
	/// </summary>
	/// <param name="screen">The page component under test.</param>
	/// <returns>The page inside a dynamic component, so one test can render any page.</returns>
	private IRenderedComponent<DynamicComponent> RenderScreen(Type screen) =>
		Render<DynamicComponent>(parameters => parameters.Add(component => component.Type, screen));
	#endregion
}
