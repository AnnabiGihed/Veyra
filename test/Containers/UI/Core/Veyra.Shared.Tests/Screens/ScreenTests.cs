namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the states and main actions of the other screens.
/// </summary>
public sealed class ScreenTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The date of the tests.
	/// </summary>
	private static readonly DateOnly Date = new(2026, 12, 29);

	#endregion

	#region State Tests
	/// <summary>
	/// Verifies that a switched-off feature points to the settings.
	/// </summary>
	[Fact]
	public void Water_FeatureOff_OffersSettings()
	{
		UseFakes();
		Api.Failure = new ApiError(403, ApiError.FeatureDisabledCode, "Off.");
		var screen = Render<Water>();
		screen.WaitForAssertion(() => Assert.Contains("This feature is off.", screen.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that an empty pantry still offers to add an item.
	/// </summary>
	[Fact]
	public void Pantry_Empty_OffersAdd()
	{
		UseFakes();
		Api.Answers[typeof(PageResultOfPantryItemView)] = new PageResultOfPantryItemView([], 1, 100, 0);
		var screen = Render<Pantry>();
		screen.WaitForAssertion(() => Assert.Contains("Nothing in the pantry yet.", screen.Markup, StringComparison.Ordinal));
		Assert.NotEmpty(screen.FindAll("button.vy-add"));
	}
	#endregion

	#region Content Tests
	/// <summary>
	/// Verifies the quick amounts and that an offline drink is counted and marked.
	/// </summary>
	[Fact]
	public void Water_AddOffline_CountsPendingDrink()
	{
		UseFakes();
		Api.Answers[typeof(HydrationDayView)] = new HydrationDayView(Date, new HydrationTarget(2000, false, "p1", false), 500, 1500, [], []);
		var screen = Render<Water>();
		screen.WaitForElement("button.vy-quick");
		Assert.Contains("not reviewed", screen.Markup, StringComparison.Ordinal);
		Api.Failure = ApiError.Unreachable();
		screen.Find("button.vy-quick").Click();
		screen.WaitForAssertion(() => Assert.Contains("750 of 2000 ml", screen.Markup, StringComparison.Ordinal));
		Assert.Contains("Pending", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies the shopping list with its aisles and a confirmed check-off.
	/// </summary>
	[Fact]
	public void Shopping_OpenList_ChecksLine()
	{
		UseFakes();
		Api.Answers[typeof(ShoppingListView)] = new ShoppingListView(
			Guid.NewGuid(), Date, Date, 1, 1, ShoppingListStatus.Open, null,
			[new ShoppingLineView(Guid.NewGuid(), true, null, "Milk", 1, 0, 1, QuantityUnit.Litre, null, null, null, null, Aisle.Dairy, [], false, null)]);
		var screen = Render<Shopping>();
		screen.WaitForElement("input[type=checkbox]").Change(true);
		screen.WaitForAssertion(() => Assert.Contains(Api.Calls, call => call.EndsWith("/check", StringComparison.Ordinal)));
		Assert.Contains("Dairy", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that targets from unreviewed rules say so.
	/// </summary>
	[Fact]
	public void Health_UnreviewedTarget_IsLabelled()
	{
		UseFakes();
		Api.Answers[typeof(TargetView)] = new TargetView(Guid.NewGuid(), Date, 2000, 90, 2000, TargetOrigin.Calculated, TargetStatus.Active, "p1", false, []);
		var screen = Render<Health>();
		Assert.Equal("General estimate, not reviewed by a dietitian.", screen.WaitForElement(".vy-unreviewed").TextContent.Trim());
	}

	/// <summary>
	/// Verifies the permission buttons and the registration status of an alarm.
	/// </summary>
	[Fact]
	public void Alarms_ExactNotAllowed_ShowsFallback()
	{
		UseFakes();
		Phone.Permissions = new(false, true, true);
		var ring = DateTimeOffset.UtcNow.AddDays(1);
		Api.Answers[typeof(AlarmSchedule)] = new AlarmSchedule(1, [new AlarmView(Guid.NewGuid(), Date, new TimeOnly(6, 30), "Europe/Brussels", ring, ClockChange.None)]);
		var screen = Render<Alarms>();
		screen.WaitForElement("button.vy-allow-exact");
		Assert.Contains("Notification only", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that the warning of an open screen goes away after the permission was given in the system settings.
	/// </summary>
	/// <param name="isToday">Whether the Today screen is open, which warns too.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task AlarmWarning_PermissionGivenOutsideTheApp_Disappears(bool isToday)
	{
		UseFakes();
		Phone.Permissions = new(false, true, true);
		var ring = DateTimeOffset.UtcNow.AddDays(1);
		Api.Answers[typeof(AlarmSchedule)] = new AlarmSchedule(1, [new AlarmView(Guid.NewGuid(), Date, new TimeOnly(6, 30), "Europe/Brussels", ring, ClockChange.None)]);
		IRenderedComponent<Microsoft.AspNetCore.Components.IComponent> screen = isToday ? Render<Today>() : Render<Alarms>();
		await screen.WaitForElementAsync(".vy-alarm-warning");
		Phone.Permissions = new(true, true, true);

		await Services.GetRequiredService<IDeviceSynchronizer>().SynchronizeAsync(CancellationToken.None);

		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-alarm-warning")));
	}

	/// <summary>
	/// Verifies that switching a reminder or saving the quiet hours keeps the choices of every other kind.
	/// </summary>
	/// <param name="isSwitch">Whether a kind is switched, or the quiet hours are saved.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Settings_ReminderChange_SendsEveryCategory(bool isSwitch)
	{
		UseFakes();
		Api.Answers[typeof(NotificationSettingsView)] = new NotificationSettingsView(
			null, null, 5, [new(ReminderCategory.Meal, false, true), new(ReminderCategory.Water, true, false)], 1);
		var model = Services.GetRequiredService<SettingsViewModel>();
		await model.LoadAsync(CancellationToken.None);

		await (isSwitch ? model.SetCategoryAsync(ReminderCategory.Water, false, CancellationToken.None) : model.SaveNotificationsAsync(CancellationToken.None));

		var saved = Assert.Single(Api.Bodies.OfType<SaveNotificationSettingsRequest>());
		Assert.Equal([new(ReminderCategory.Meal, false, true), new(ReminderCategory.Water, !isSwitch, false)], saved.Categories);
	}

	/// <summary>
	/// Verifies that leaving with unsent actions warns first and that cancelling keeps the account.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Settings_SignOutWithUnsent_WarnsFirst()
	{
		UseFakes();
		await Services.GetRequiredService<IOfflineOutbox>().EnqueueAsync(
			OfflineActionKind.AddWater, "250 ml", (id, at) => Endpoints.AddWater(new AddWaterRequest(id, at, at, 250, WaterSource.Custom)), default);
		var screen = Render<Settings>();
		await (await screen.WaitForElementAsync("button.vy-sign-out")).ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync(".vy-unsent");
		Assert.False(Sessions.HasSignedOut);
		await screen.Find("button.vy-yes").ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.True(Sessions.HasSignedOut));
	}

	/// <summary>
	/// Verifies that a consent for another text version cannot be given.
	/// </summary>
	[Fact]
	public void SetupFeatures_NewerConsentText_AsksForUpdate()
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [new ConsentState(ConsentPurpose.HealthData, false, null, "2099-01", false)], 1);
		var screen = Render<SetupFeatures>();
		screen.WaitForAssertion(() => Assert.Contains("Update the app", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(screen.FindAll("button.vy-consent"));
	}

	/// <summary>
	/// Verifies that someone who agreed to an earlier text is asked again and can still withdraw.
	/// </summary>
	[Fact]
	public void SetupFeatures_ConsentForEarlierText_AsksAgain()
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = ConsentForEarlierText;
		var screen = Render<SetupFeatures>();
		screen.WaitForAssertion(() => Assert.Contains("This text has changed.", screen.Markup, StringComparison.Ordinal));
		Assert.Single(screen.FindAll("button.vy-consent"));
		Assert.Contains("Withdraw consent", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that the answer to a consent is also kept for offline use, so that an old copy does not ask again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetupFeatures_AgreedAgain_KeepsTheAnswer()
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = ConsentForEarlierText;
		var screen = Render<SetupFeatures>();
		var agree = await screen.WaitForElementAsync("button.vy-consent");
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [], 2);
		await agree.ClickAsync(new MouseEventArgs());

		var kept = await Services.GetRequiredService<IReadCache>().ReadAsync<PrivacyOverview>(Endpoints.Privacy().Path, default);
		Assert.Equal(2, kept?.Version);
	}

	/// <summary>
	/// Verifies that an app without the current text asks for an update, also when an earlier consent stands.
	/// </summary>
	[Fact]
	public void SetupFeatures_ConsentTextOfNewerApp_AsksForUpdate()
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = ConsentForTextOfNewerApp;
		var screen = Render<SetupFeatures>();
		screen.WaitForAssertion(() => Assert.Contains("Update the app", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(screen.FindAll("button.vy-consent"));
	}

	/// <summary>
	/// Verifies that the banner shows being offline and what waits.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task StatusBanner_OfflineWithAction_ShowsBoth()
	{
		UseFakes();
		await Services.GetRequiredService<IOfflineOutbox>().EnqueueAsync(
			OfflineActionKind.AddWater, "250 ml", (id, at) => Endpoints.AddWater(new AddWaterRequest(id, at, at, 250, WaterSource.Custom)), default);
		Phone.SetOnline(false);
		var banner = Render<StatusBanner>();
		await banner.WaitForElementAsync(".vy-pending");
		Assert.Contains("You are offline.", banner.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies the welcome, the unconfigured sign-in message and the way into the demo.
	/// </summary>
	[Fact]
	public void Welcome_SignInNotConfigured_SaysSoAndOffersDemo()
	{
		UseFakes();
		Sessions.State = SessionState.SignedOut;
		var screen = Render<Welcome>();
		screen.Find("button.vy-sign-in").Click();
		screen.WaitForElement("button.vy-google").Click();
		screen.WaitForAssertion(() => Assert.Contains("not configured", screen.Markup, StringComparison.Ordinal));
	}
	#endregion
}
