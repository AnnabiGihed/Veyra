namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that saving the sleep profile leads to a proposal, and which mornings the screen announces.
/// </summary>
public sealed class SleepViewModelTests : AppContext
{
	#region Constants
	/// <summary>
	/// The call that saves the profile.
	/// </summary>
	private const string SaveCall = "PUT sleep/profile";

	/// <summary>
	/// The call that asks for a plan to review.
	/// </summary>
	private const string ProposeCall = "POST schedule/proposals";
	#endregion

	#region Save Tests
	/// <summary>
	/// Verifies that a saved profile is followed by a proposal.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveProfileAsync_Saved_ProposesPlan()
	{
		var model = await LoadAsync();
		Fill(model.Form);
		Api.Answers[typeof(SleepProfileView)] = Saved(model.Form);

		await model.SaveProfileAsync(CancellationToken.None);

		Assert.Equal([SaveCall, ProposeCall], Api.Calls.Where(call => call is SaveCall or ProposeCall), StringComparer.Ordinal);
	}

	/// <summary>
	/// Verifies that a refused save asks for no proposal and keeps what was entered.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveProfileAsync_Refused_ProposesNothingAndKeepsEntries()
	{
		var model = await LoadAsync();
		Fill(model.Form);
		Api.ChangeFailure = new ApiError(409, "Sleep.Profile.VersionMismatch", "Changed elsewhere.");

		await model.SaveProfileAsync(CancellationToken.None);

		Assert.Contains(SaveCall, Api.Calls, StringComparer.Ordinal);
		Assert.DoesNotContain(ProposeCall, Api.Calls, StringComparer.Ordinal);
		Assert.Equal(new TimeOnly(9, 0), model.Form.UsualStart);
		Assert.True(model.IsProblem);
	}
	#endregion

	#region Recommendation Tests
	/// <summary>
	/// Verifies that a child is referred to a doctor and is offered nothing to use.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Recommend_Child_RefersToDoctor()
	{
		UseFakes();
		Api.Answers[typeof(SleepAdvice)] = new SleepAdvice(SleepAdviceOutcome.NotCovered, null);
		var screen = Render<Veyra.Shared.Screens.Sleep>();

		await (await screen.WaitForElementAsync("button.vy-recommend")).ClickAsync(new MouseEventArgs());

		await screen.WaitForElementAsync(".vy-not-covered");
		Assert.Empty(screen.FindAll(".vy-use-advice"));
		Assert.Empty(screen.FindAll(".vy-age-group"));
	}

	/// <summary>
	/// Verifies that a typed sleep that cannot be used is not saved.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveProfileAsync_NoUsableSleep_SendsNothing()
	{
		var model = await LoadAsync();
		Fill(model.Form);
		model.Form.SleepNeedMinutes = null;

		await model.SaveProfileAsync(CancellationToken.None);

		Assert.DoesNotContain(SaveCall, Api.Calls, StringComparer.Ordinal);
		Assert.True(model.IsProblem);
	}

	/// <summary>
	/// Verifies that the age is asked for when the server does not know it, and that the recommendation only fills the form.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Recommend_AgeUnknown_AsksThenFillsTheForm()
	{
		UseFakes();
		Api.Answers[typeof(SleepAdvice)] = new SleepAdvice(SleepAdviceOutcome.AgeNeeded, null);
		var screen = Render<Veyra.Shared.Screens.Sleep>();
		await (await screen.WaitForElementAsync("button.vy-recommend")).ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync(".vy-age-group");
		Api.Answers[typeof(SleepAdvice)] = new SleepAdvice(
			SleepAdviceOutcome.Recommended, new SleepRecommendation(SleepAgeGroup.Senior, 420, 480, 465, 14, new SleepPattern(420, 525, 450, 150)));

		await screen.InvokeAsync(() => screen.FindAll(".vy-age-group input")[2].ChangeAsync("on"));
		await (await screen.WaitForElementAsync("button.vy-use-advice")).ClickAsync(new MouseEventArgs());

		await screen.WaitForElementAsync(".vy-used");
		Assert.Equal([null, SleepAgeGroup.Senior], Api.Bodies.OfType<RecommendSleepNeedRequest>().Select(request => request.AgeGroup));
		Assert.Equal("7", screen.Find("input.vy-hours").GetAttribute("value"));
		Assert.Equal("45", screen.Find("input.vy-minutes").GetAttribute("value"));
		Assert.Contains("about 2 h 30 min of sleep less", screen.Markup, StringComparison.Ordinal);
		Assert.DoesNotContain(SaveCall, Api.Calls, StringComparer.Ordinal);
	}
	#endregion

	#region Morning Tests
	/// <summary>
	/// Verifies that past mornings and days without an alarm are left out, and that the soonest three are shown.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindComingMornings_MixedDays_ReturnsSoonestThreeWithAlarm()
	{
		var today = new DateOnly(2026, 12, 29);
		Api.Answers[typeof(PlanView)] = new PlanView(
			1, DateTimeOffset.UnixEpoch, today, today.AddDays(5),
			[Morning(today.AddDays(4), true), Morning(today, true), Morning(today.AddDays(1), false), Morning(today.AddDays(3), true), Morning(today.AddDays(2), true), Morning(today.AddDays(5), true)],
			[], []);

		var model = await LoadAsync();

		Assert.Equal([today.AddDays(2), today.AddDays(3), today.AddDays(4)], model.FindComingMornings().Select(day => day.Date));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the sleep screen with the fakes.
	/// </summary>
	/// <returns>The view model after its first reading.</returns>
	private async Task<SleepViewModel> LoadAsync()
	{
		UseFakes();
		var model = Services.GetRequiredService<SleepViewModel>();
		await model.LoadAsync(CancellationToken.None).ConfigureAwait(false);
		return model;
	}

	/// <summary>
	/// Enters what a person has to tell before the profile can be saved.
	/// </summary>
	/// <param name="form">The form.</param>
	private static void Fill(SleepForm form)
	{
		form.UsualStart = new TimeOnly(9, 0);
		form.UsualEnd = new TimeOnly(17, 30);
		form.CommuteMinutes = 30;
	}

	/// <summary>
	/// Answers a form as the server would after saving it.
	/// </summary>
	/// <param name="form">A complete form.</param>
	/// <returns>The saved profile.</returns>
	private static SleepProfileView Saved(SleepForm form) => new(
		1,
		new SleepSettings(
			form.Days.Select(form.HoursOf).ToList(), form.CommuteMode, 30, form.ArrivalBufferMinutes, form.VariabilityBufferMinutes, form.SleepNeedMinutes ?? 0,
			form.SleepOnsetMinutes, form.WindDownMinutes, form.GetUpMinutes, form.MorningBufferMinutes, null, null, null));

	/// <summary>
	/// Creates a planned day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="hasAlarm">Whether an alarm rings at six that morning.</param>
	/// <returns>The day without tasks or conflicts.</returns>
	private static DayPlan Morning(DateOnly date, bool hasAlarm) => new(
		date, hasAlarm ? new TimeOnly(6, 0) : null, hasAlarm ? new DateTimeOffset(date, new TimeOnly(6, 0), TimeSpan.Zero) : null,
		ClockChange.None, null, null, null, null, 0, 0, 0, [], [], [], []);
	#endregion
}
