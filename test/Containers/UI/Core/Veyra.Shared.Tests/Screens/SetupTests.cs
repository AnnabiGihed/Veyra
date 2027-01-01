namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies the guided setup and the card on Today that leads back to it.
/// </summary>
public sealed class SetupTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// A day without any section.
	/// </summary>
	private static readonly TodayView EmptyDay = new(new DateOnly(2026, 12, 29), null, null, null, null, null, null, null, null, null);

	/// <summary>
	/// A day with an empty routine section.
	/// </summary>
	private static readonly TodayView Day = EmptyDay with { Routines = new TodayRoutines([], null) };

	/// <summary>
	/// A health profile of an adult.
	/// </summary>
	private static readonly HealthProfileView Profile = new(new DateOnly(1990, 1, 1), FormulaReference.Unspecified, 170, ActivityLevel.Light, null, [], 1);
	#endregion

	#region Step Tests
	/// <summary>
	/// Verifies that the first start asks for features and then for what those need.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Setup_FirstStart_AsksForFeaturesThenTheirValues()
	{
		UseFakes();
		Miss(SetupStep.Features);
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [], 1);
		var screen = Render<Setup>();
		var next = await screen.WaitForElementAsync("button.vy-next");
		Miss(SetupStep.Shopping);

		await next.ClickAsync(new());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Where and when you shop", screen.Markup, StringComparison.Ordinal));
		Assert.Contains("Step 2 of 2", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that Back opens the step before, also from the end, and that the first step leaves Back to the app.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Setup_Back_OpensTheStepBefore()
	{
		var back = new FakeBackButton();
		Services.AddSingleton<IBackButton>(back);
		UseFakes();
		Miss(SetupStep.Sleep, SetupStep.Shopping);
		var screen = Render<Setup>();
		await (await screen.WaitForElementAsync("button.vy-skip")).ClickAsync(new());
		await screen.WaitForAssertionAsync(() => Assert.Contains("Step 2 of 2", screen.Markup, StringComparison.Ordinal));
		await screen.Find("button.vy-skip").ClickAsync(new());
		await screen.WaitForElementAsync("p.vy-left-over");

		await screen.InvokeAsync(back.Press);
		await screen.WaitForAssertionAsync(() => Assert.Contains("Step 2 of 2", screen.Markup, StringComparison.Ordinal));
		await screen.InvokeAsync(back.Press);

		await screen.WaitForAssertionAsync(() => Assert.Contains("Step 1 of 2", screen.Markup, StringComparison.Ordinal));
		Assert.Equal(0, back.Answers);
	}

	/// <summary>
	/// Verifies that skipped steps are named at the end and not asked again during the visit.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Setup_EveryStepSkipped_NamesWhatIsLeft()
	{
		UseFakes();
		Miss(SetupStep.Sleep, SetupStep.Shopping);
		var screen = Render<Setup>();
		await (await screen.WaitForElementAsync("button.vy-skip")).ClickAsync(new());
		await screen.WaitForAssertionAsync(() => Assert.Contains("Step 2 of 2", screen.Markup, StringComparison.Ordinal));

		await screen.Find("button.vy-skip").ClickAsync(new());

		var left = await screen.WaitForElementAsync("p.vy-left-over");
		Assert.Contains("work and sleep, shopping day and stores", left.TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that someone who turns nothing on is not promised a reminder.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Setup_NoFeatureChosen_PointsToSettings()
	{
		UseFakes();
		Miss(SetupStep.Features);
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [], 1);
		var screen = Render<Setup>();

		await (await screen.WaitForElementAsync("button.vy-next")).ClickAsync(new());

		await screen.WaitForAssertionAsync(() => Assert.Contains("No feature is on yet", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(screen.FindAll("p.vy-left-over"));
	}

	/// <summary>
	/// Verifies that a person with everything filled in goes straight to Today.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Setup_NothingMissing_GoesToToday()
	{
		UseFakes();
		Miss();
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("setup");

		var screen = Render<Setup>();

		await screen.WaitForAssertionAsync(() => Assert.Equal(navigation.BaseUri, navigation.Uri));
	}

	/// <summary>
	/// Verifies that a saved step moves on, and a refused one stays with its problem.
	/// </summary>
	/// <param name="isRefused">Whether the server refuses the preferences.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task SetupShopping_Saved_MovesOnOnlyWhenTaken(bool isRefused)
	{
		UseFakes();
		var details = new ShoppingPreferenceDetails(DayOfWeek.Friday, new TimeOnly(18, 0), [], SalesChannel.Shelf, false, new TimeOnly(19, 0), false, true);
		Api.Answers[typeof(ShoppingPreferencesView)] = new ShoppingPreferencesView(details, 1);
		Api.ChangeFailure = isRefused ? new ApiError(400, "Shopping.Invalid", "Refused.") : null;
		var isDone = false;
		var screen = Render<SetupShopping>(parameters => parameters.Add(step => step.OnDone, () => isDone = true));

		await (await screen.WaitForElementAsync("button.vy-next")).ClickAsync(new());

		Assert.Equal(!isRefused, isDone);
		Assert.Equal(isRefused, screen.Find(".vy-message").TextContent.Contains("Refused.", StringComparison.Ordinal));
	}
	#endregion

	#region Body Tests
	/// <summary>
	/// Verifies that a weight is needed for a target and nothing is sent without it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetupBody_NoWeight_AsksForIt()
	{
		UseFakes();
		Api.Answers[typeof(HealthProfileView)] = Profile;
		var screen = Render<SetupBody>();

		await (await screen.WaitForElementAsync("button.vy-next")).ClickAsync(new());

		Assert.NotEmpty(screen.FindAll("[role=alert]"));
		Assert.DoesNotContain(Api.Calls, call => !call.StartsWith("GET", StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that someone with a health concern finishes without a weight or a target.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetupBody_HealthConcern_FinishesWithoutTarget()
	{
		UseFakes();
		Api.Answers[typeof(HealthProfileView)] = Profile with { Concerns = [HealthConcern.Diabetes] };
		var isDone = false;
		var screen = Render<SetupBody>(parameters => parameters.Add(step => step.OnDone, () => isDone = true));

		await (await screen.WaitForElementAsync("button.vy-next")).ClickAsync(new());

		Assert.True(isDone);
		Assert.Empty(screen.FindAll(".vy-new-weight"));
		Assert.DoesNotContain(Api.Calls, call => call.Contains("targets/proposals", StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that the weight is saved and the step waits for the answer to the proposed target.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetupBody_WithWeight_WaitsForAnswerToTarget()
	{
		UseFakes();
		Api.Answers[typeof(HealthProfileView)] = Profile;
		Api.Answers[typeof(WeightView)] = new WeightView(Guid.NewGuid(), new DateOnly(2026, 12, 29), 70, MeasurementSource.Manual, null);
		Api.Answers[typeof(TargetProposalView)] = new TargetProposalView(TargetOutcome.Infeasible, [], "p1", false, null, null);
		var isDone = false;
		var screen = Render<SetupBody>(parameters => parameters.Add(step => step.OnDone, () => isDone = true));
		await (await screen.WaitForElementAsync("input.vy-new-weight")).ChangeAsync(new() { Value = "70" });

		await screen.Find("button.vy-next").ClickAsync(new());
		var decline = await screen.WaitForElementAsync("button.vy-decline-target");
		var wasDoneEarly = isDone;
		await decline.ClickAsync(new());

		Assert.False(wasDoneEarly);
		Assert.True(isDone);
		Assert.Contains(Api.Calls, call => call.StartsWith("POST health/weights", StringComparison.Ordinal));
	}
	#endregion

	#region Today Tests
	/// <summary>
	/// Verifies that Today asks to read a consent text that changed after the person agreed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_ConsentForEarlierText_ShowsCard()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day;
		Api.Answers[typeof(PrivacyOverview)] = ConsentForEarlierText;

		var screen = Render<Today>();

		Assert.NotNull(await screen.WaitForElementAsync(".vy-new-consent a[href=settings]"));
	}

	/// <summary>
	/// Verifies that Today shows no card while the app does not have the text the server asks for.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_ConsentTextOfNewerApp_ShowsNoCard()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day;
		Api.Answers[typeof(PrivacyOverview)] = ConsentForTextOfNewerApp;

		var screen = Render<Today>();
		await screen.WaitForElementAsync(".vy-routines");

		Assert.Empty(screen.FindAll(".vy-new-consent"));
	}

	/// <summary>
	/// Verifies that Today names what is missing, and that "later" hides it, also after the screen is opened again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_StepMissing_ShowsCardUntilSnoozed()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day;
		Miss(SetupStep.Meals);
		var screen = Render<Today>();
		await screen.WaitForAssertionAsync(() => Assert.Contains("meal preferences", screen.Markup, StringComparison.Ordinal));

		await screen.Find("button.vy-snooze").ClickAsync(new());
		var again = Render<Today>();
		await again.WaitForElementAsync(".vy-routines");

		Assert.Empty(screen.FindAll(".vy-setup-card"));
		Assert.Empty(again.FindAll(".vy-setup-card"));
	}

	/// <summary>
	/// Verifies that the card comes back after the week.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_SnoozePassed_ShowsCardAgain()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day;
		Miss(SetupStep.Meals);
		var now = Services.GetRequiredService<TimeProvider>().GetUtcNow();
		await Services.GetRequiredService<IReadCache>().WriteAsync(Endpoints.SetupSnoozeKey, new SetupSnooze(now), default);

		var screen = Render<Today>();

		Assert.NotNull(await screen.WaitForElementAsync(".vy-setup-card"));
	}

	/// <summary>
	/// Verifies that an empty day leads to the setup while no feature is on, and otherwise to the settings.
	/// </summary>
	/// <param name="hasNoFeatures">Whether no feature is on.</param>
	/// <param name="path">The expected link.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(true, "setup")]
	[InlineData(false, "settings")]
	public async Task Today_Empty_LinksToWhatHelps(bool hasNoFeatures, string path)
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = EmptyDay;
		Api.Answers[typeof(SetupView)] = new SetupView(hasNoFeatures ? [SetupStep.Features] : []);

		var screen = Render<Today>();

		var link = await screen.WaitForElementAsync("a.vy-button-link");
		Assert.Equal(path, link.GetAttribute("href"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lets the server miss some steps.
	/// </summary>
	/// <param name="steps">The steps.</param>
	private void Miss(params SetupStep[] steps) => Api.Answers[typeof(SetupView)] = new SetupView(steps);
	#endregion
}
