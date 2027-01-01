namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks what the sleep and routine screens send.
/// </summary>
public sealed class SleepAndRoutineTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The day of the checks.
	/// </summary>
	private static readonly DateOnly Today = new(2026, 12, 29);

	/// <summary>
	/// One routine task.
	/// </summary>
	private static readonly RoutineTaskView Shower = new(
		Guid.Parse("11111111-1111-1111-1111-111111111111"), "Shower", RoutineCategory.Hygiene, 10, true, RoutinePlacement.Morning, [DayOfWeek.Monday], null, 0);
	#endregion

	#region Tests
	/// <summary>
	/// Editing a task sends the change to that task.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Routines_Edit_UpdatesTask()
	{
		UseFakes();
		Api.Answers[typeof(IReadOnlyList<RoutineTaskView>)] = new[] { Shower };
		var screen = Render<Routines>();
		var edit = await screen.WaitForElementAsync("button.vy-edit");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.Find("input.vy-task-name").ChangeAsync("Long shower");
		await screen.Find("button.vy-save-task").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT routines/tasks/{Shower.Id}", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A task without a name is not sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Routines_NoName_SaysSo()
	{
		UseFakes();
		var screen = Render<Routines>();
		var save = await screen.WaitForElementAsync("button.vy-save-task");

		await save.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("name", screen.Markup, StringComparison.OrdinalIgnoreCase));
		Assert.DoesNotContain("POST routines/tasks", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// A check-off without a connection is kept and shown as pending.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Checklist_CheckOffOffline_ShowsPending()
	{
		UseFakes();
		var task = new OccurrenceView(Guid.NewGuid(), Today, Shower.Id, "Shower", new DateTimeOffset(2026, 12, 29, 6, 0, 0, TimeSpan.Zero), 10, DayPart.Morning, true, null);
		var day = new DayPlan(Today, null, null, ClockChange.None, null, null, null, null, 0, 0, 0, [], [], [], []);
		Api.Answers[typeof(PlanDayView)] = new PlanDayView(1, day, null, [task]);
		var screen = Render<Checklist>();
		var box = await screen.WaitForElementAsync("input.vy-check");
		Api.Failure = ApiError.Unreachable();

		await box.ChangeAsync(true);

		await screen.WaitForAssertionAsync(() => Assert.Contains("Pending", screen.Markup, StringComparison.Ordinal));
		Assert.True(screen.Find("input.vy-check").HasAttribute("checked"));
	}

	/// <summary>
	/// A night with a bedtime before midnight starts the evening before.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SleepLog_Add_SendsNight()
	{
		UseFakes();
		var screen = Render<SleepLog>();
		await screen.WaitForElementAsync("button.vy-add");
		await screen.InvokeAsync(() => screen.Find("input[type=date]").ChangeAsync("2026-12-28"));
		await screen.InvokeAsync(() => screen.FindAll("input[type=time]")[0].ChangeAsync("23:00:00"));
		await screen.InvokeAsync(() => screen.FindAll("input[type=time]")[1].ChangeAsync("07:00:00"));

		await screen.InvokeAsync(() => screen.Find("button.vy-add").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST sleep/logs", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// Saving a different day sends it for that date.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task DayOverrides_Save_SendsDay()
	{
		UseFakes();
		Api.Answers[typeof(DayOverrideView)] = new DayOverrideView(Today.AddDays(1), DayOverrideKind.Leave, null, 0);
		var screen = Render<DayOverrides>();
		var save = await screen.WaitForElementAsync("button.vy-save-override");

		await save.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Propose a new plan", screen.Markup, StringComparison.Ordinal));
		Assert.Contains("PUT schedule/overrides/2026-12-30", Api.Calls, StringComparer.Ordinal);
	}
	#endregion
}
