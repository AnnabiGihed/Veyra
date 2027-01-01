namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks activity plans, pauses, the reschedule suggestion and estimated energy.
/// </summary>
public sealed class ActivityTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The day of the checks.
	/// </summary>
	private static readonly DateOnly Today = new(2026, 12, 29);
	#endregion

	#region Tests
	/// <summary>
	/// A paused day can be resumed, and the suggestion and estimate are shown.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Activity_Paused_Resumes()
	{
		UseFakes();
		var session = new SessionView(
			Guid.NewGuid(), Today, ActivityKind.Run, 30, DateTimeOffset.UnixEpoch, MeasurementSource.Manual, null, 250, false, "p1", false);
		Api.Answers[typeof(ActivityDayView)] = new ActivityDayView(
			Today, [], [session], new PauseView(Guid.NewGuid(), PauseReason.Injury, Today.AddDays(-3), null), null, null,
			new RescheduleSuggestion(Guid.NewGuid(), Today.AddDays(-1), Today.AddDays(1)));
		var screen = Render<Activity>();
		var resume = await screen.WaitForElementAsync("button.vy-resume");

		await resume.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST activity/pauses/end", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("about 250 kcal", screen.Markup, StringComparison.Ordinal);
		Assert.Contains("You missed", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Planning a weekly activity and pausing reach the server.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Activity_PlanAndPause_AreSent()
	{
		UseFakes();
		Api.Answers[typeof(ActivityDayView)] = new ActivityDayView(Today, [], [], null, null, null, null);
		var screen = Render<Activity>();
		await screen.WaitForElementAsync("button.vy-save-plan");
		await screen.InvokeAsync(() => screen.Find("input[type=time]").ChangeAsync("18:00:00"));
		await screen.InvokeAsync(() => screen.Find("input.vy-plan-minutes").ChangeAsync("30"));

		await screen.InvokeAsync(() => screen.Find("button.vy-save-plan").ClickAsync(new MouseEventArgs()));
		await screen.WaitForAssertionAsync(() => Assert.Contains("POST activity/plans", Api.Calls, StringComparer.Ordinal));
		await screen.Find("button.vy-pause").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST activity/pauses", Api.Calls, StringComparer.Ordinal));
	}
	#endregion
}
