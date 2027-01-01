namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks check-ins, guidance, goal progress and the weigh-in reminder.
/// </summary>
public sealed class HealthTests : AppContext
{
	#region Tests
	/// <summary>
	/// Guidance is previewed before it can be applied.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Guidance_PreviewThenApply_AreSent()
	{
		UseFakes();
		var content = new GuidanceContent(GuidanceKind.Dietitian, "An", new DateOnly(2026, 12, 1), new GuidanceLimits(1800, null, null, null, false), [], null);
		var item = new GuidanceView(Guid.NewGuid(), GuidanceStatus.Draft, null, 1, [new GuidanceRevisionView(1, content, DateTimeOffset.UnixEpoch)]);
		var candidate = new TargetCandidate(TargetOutcome.Eligible, new TargetValues(2000, 90, 2000), [], "p1", false);
		Api.Answers[typeof(IReadOnlyList<GuidanceView>)] = new[] { item };
		Api.Answers[typeof(GuidancePreview)] = new GuidancePreview(true, candidate, candidate);
		var screen = Render<Guidance>();
		await (await screen.WaitForElementAsync("button.vy-preview")).ClickAsync(new MouseEventArgs());

		await (await screen.WaitForElementAsync("button.vy-apply")).ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST health/guidance/{item.Id}/application", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// Answering a health question reaches the server.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task CheckIns_Answer_IsSent()
	{
		UseFakes();
		Api.Answers[typeof(CheckInView)] = new CheckInView(true, 12, [CheckInTopic.GeneralCheckUp], null, true, []);
		var screen = Render<CheckIns>();
		var answer = await screen.WaitForElementAsync("button.vy-answer");

		await answer.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST health/check-ins/answer", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("A check-in is due.", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Progress towards the goal is shown and the weigh-in reminder can be switched on.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Health_GoalAndReminder_AreShownAndSaved()
	{
		UseFakes();
		var today = new DateOnly(2026, 12, 29);
		Api.Answers[typeof(IReadOnlyList<WeightView>)] = new[] { new WeightView(Guid.NewGuid(), today, 75, MeasurementSource.Manual, null) };
		Api.Answers[typeof(WeightGoalView)] = new WeightGoalView(WeightGoalKind.Lose, 70, null, 80, today.AddDays(-30), 1);
		Api.Answers[typeof(NotificationSettingsView)] = new NotificationSettingsView(
			null, null, 5, [new(ReminderCategory.Meal, false, true), new(ReminderCategory.WeighIn, false, true)], 1);
		var screen = Render<Health>();
		var reminder = await screen.WaitForElementAsync("input.vy-weigh-in");

		await reminder.ChangeAsync(true);

		await screen.WaitForAssertionAsync(() => Assert.Contains("PUT notifications/settings", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("50% of your goal", screen.Markup, StringComparison.Ordinal);

		// A kind left out of the request would go back to its default, and the server refuses one without its grouping.
		var saved = Assert.Single(Api.Bodies.OfType<SaveNotificationSettingsRequest>());
		Assert.Equal([new(ReminderCategory.Meal, false, true), new(ReminderCategory.WeighIn, true, true)], saved.Categories);
	}

	/// <summary>
	/// No weight is proposed: the last one is shown as text, an empty field is refused, and a typed one is sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Health_Weight_StartsEmptyAndIsOnlySentWhenTyped()
	{
		UseFakes();
		var last = new WeightView(Guid.NewGuid(), new DateOnly(2026, 12, 20), 73.8m, MeasurementSource.Manual, null);
		Api.Answers[typeof(IReadOnlyList<WeightView>)] = new[] { last };
		var screen = Render<Health>();
		await screen.WaitForElementAsync("p.vy-last-weight");

		Assert.Equal(string.Empty, screen.Find("input.vy-new-weight").GetAttribute("value"));
		Assert.Contains("Last recorded: 73,8 kg", screen.Markup, StringComparison.Ordinal);
		await screen.InvokeAsync(() => screen.Find("button.vy-log-weight").ClickAsync(new MouseEventArgs()));
		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("POST", StringComparison.Ordinal));
		Assert.Contains("Nothing was saved", screen.Markup, StringComparison.Ordinal);

		await screen.InvokeAsync(() => screen.Find("input.vy-new-weight").ChangeAsync("74,1"));
		await screen.InvokeAsync(() => screen.Find("button.vy-log-weight").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => call.StartsWith("POST", StringComparison.Ordinal)));
	}

	/// <summary>
	/// Without a profile no birth date and no height are proposed, so nothing is saved until both are filled in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Health_NewProfile_StartsEmptyAndIsRefused()
	{
		UseFakes();
		var screen = Render<Health>();
		await screen.WaitForElementAsync("button.vy-save-profile");

		Assert.Equal(string.Empty, screen.Find("input.vy-height").GetAttribute("value"));
		await screen.InvokeAsync(() => screen.Find("button.vy-save-profile").ClickAsync(new MouseEventArgs()));

		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("PUT", StringComparison.Ordinal));
		Assert.Contains("Nothing was saved", screen.Markup, StringComparison.Ordinal);
	}
	#endregion
}
