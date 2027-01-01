namespace Veyra.Domain.Tests.Features.Notifications;

using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which proposals become notifications.
/// </summary>
public sealed class ReminderPlannerTests
{
	#region Static Instances
	/// <summary>
	/// A day in winter, when UTC is used as the home zone.
	/// </summary>
	private static readonly DateTimeOffset Noon = new(2027, 1, 11, 12, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The identifier of the thing a reminder is about.
	/// </summary>
	private static readonly Guid Subject = Guid.CreateVersion7();
	#endregion

	#region Category And Quiet Hours Tests
	/// <summary>
	/// Verifies that a kind switched off is left out with its reason.
	/// </summary>
	[Fact]
	public void Plan_CategoryOff_Drops()
	{
		var choices = Choices(new CategoryPreference(ReminderCategory.Meal, false, false));

		var plan = Plan(choices, 0, Candidate(ReminderCategory.Meal, 0));

		Assert.Empty(plan.Reminders);
		Assert.Equal(DropReason.CategoryOff, Assert.Single(plan.Dropped).Reason);
	}

	/// <summary>
	/// Verifies that the weekly weigh-in is off until chosen.
	/// </summary>
	[Fact]
	public void Plan_WeighInByDefault_Drops()
	{
		var plan = Plan(NotificationSettingsDetails.Default, 0, Candidate(ReminderCategory.WeighIn, 0));

		Assert.Equal(DropReason.CategoryOff, Assert.Single(plan.Dropped).Reason);
	}

	/// <summary>
	/// Verifies that nothing is delivered in quiet hours that cross midnight.
	/// </summary>
	/// <param name="minutes">The minutes after noon.</param>
	/// <param name="isQuiet">True when that moment is quiet.</param>
	[Theory]
	[InlineData(599, false)]
	[InlineData(600, true)]
	[InlineData(1139, true)]
	[InlineData(1140, false)]
	public void Plan_QuietHours_DropsInside(int minutes, bool isQuiet)
	{
		var plan = Plan(NotificationSettingsDetails.Default, 0, Candidate(ReminderCategory.Routine, minutes));

		Assert.Equal(isQuiet, plan.Dropped.Any(drop => drop.Reason == DropReason.QuietHours));
		Assert.Equal(isQuiet, plan.Reminders.Count == 0);
	}
	#endregion

	#region Grouping Tests
	/// <summary>
	/// Verifies that reminders within ten minutes of the first become one when grouping is on.
	/// </summary>
	[Fact]
	public void Plan_Grouped_JoinsWithinTheWindow()
	{
		var choices = Choices(new CategoryPreference(ReminderCategory.Supplement, true, true));

		var plan = Plan(
			choices,
			0,
			Candidate(ReminderCategory.Supplement, 0),
			Candidate(ReminderCategory.Supplement, 10),
			Candidate(ReminderCategory.Supplement, 11));

		Assert.Equal([2, 1], plan.Reminders.Select(reminder => reminder.Items.Count));
	}

	/// <summary>
	/// Verifies that without grouping each proposal stands alone.
	/// </summary>
	[Fact]
	public void Plan_NotGrouped_KeepsEach()
	{
		var plan = Plan(NotificationSettingsDetails.Default, 0, Candidate(ReminderCategory.Supplement, 0), Candidate(ReminderCategory.Supplement, 1));

		Assert.Equal(2, plan.Reminders.Count);
	}
	#endregion

	#region Budget Tests
	/// <summary>
	/// Verifies that the daily budget goes to the kinds of highest priority, whatever their time.
	/// </summary>
	[Fact]
	public void Plan_OverBudget_KeepsByPriority()
	{
		var choices = NotificationSettingsDetails.Default with { DailyBudget = 2 };

		var plan = Plan(
			choices,
			5,
			Candidate(ReminderCategory.Water, 0),
			Candidate(ReminderCategory.Shopping, 1),
			Candidate(ReminderCategory.Meal, 2),
			Candidate(ReminderCategory.Supplement, 3));

		Assert.Equal([ReminderCategory.Meal, ReminderCategory.Supplement], plan.Reminders.Select(reminder => reminder.Category));
		Assert.Equal(2, plan.Dropped.Count(drop => drop.Reason == DropReason.DailyBudget));
	}

	/// <summary>
	/// Verifies that every day has its own budget.
	/// </summary>
	[Fact]
	public void Plan_TwoDays_HaveOwnBudgets()
	{
		var choices = NotificationSettingsDetails.Default with { DailyBudget = 1 };

		var plan = Plan(choices, 0, Candidate(ReminderCategory.Meal, 0), Candidate(ReminderCategory.Meal, 24 * 60));

		Assert.Equal(2, plan.Reminders.Count);
	}

	/// <summary>
	/// Verifies that water keeps its own cap inside the budget.
	/// </summary>
	[Fact]
	public void Plan_WaterAboveItsCap_Drops()
	{
		var plan = Plan(
			NotificationSettingsDetails.Default,
			1,
			Candidate(ReminderCategory.Water, 0),
			Candidate(ReminderCategory.Water, 60));

		Assert.Single(plan.Reminders);
		Assert.Equal(DropReason.WaterCap, Assert.Single(plan.Dropped).Reason);
	}
	#endregion

	#region Identity Tests
	/// <summary>
	/// Verifies that the identifier stays for the same proposal and changes with its moment.
	/// </summary>
	[Fact]
	public void StableId_SameProposal_IsSame()
	{
		var first = ReminderPlanner.StableId(ReminderCategory.Meal, Subject, Noon);

		Assert.Equal(first, ReminderPlanner.StableId(ReminderCategory.Meal, Subject, Noon));
		Assert.NotEqual(first, ReminderPlanner.StableId(ReminderCategory.Meal, Subject, Noon.AddMinutes(1)));
		Assert.NotEqual(first, ReminderPlanner.StableId(ReminderCategory.Water, Subject, Noon));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the default choices with one kind changed.
	/// </summary>
	/// <param name="preference">The kind.</param>
	/// <returns>The choices.</returns>
	private static NotificationSettingsDetails Choices(CategoryPreference preference) =>
		NotificationSettingsDetails.Default with { Categories = [preference] };

	/// <summary>
	/// Proposes a reminder some minutes after noon.
	/// </summary>
	/// <param name="category">The kind.</param>
	/// <param name="minutes">The minutes.</param>
	/// <returns>The proposal.</returns>
	private static ReminderCandidate Candidate(ReminderCategory category, int minutes) =>
		new(category, Noon.AddMinutes(minutes), Subject, 0, "Code", null);

	/// <summary>
	/// Plans proposals in UTC.
	/// </summary>
	/// <param name="choices">The choices.</param>
	/// <param name="waterCap">The most water reminders a day.</param>
	/// <param name="candidates">The proposals.</param>
	/// <returns>The plan.</returns>
	private static ReminderPlan Plan(NotificationSettingsDetails choices, int waterCap, params ReminderCandidate[] candidates) =>
		ReminderPlanner.Plan(candidates, new ReminderRules(choices, waterCap, TimeZoneInfo.Utc, DateTimeOffset.MinValue));
	#endregion
}
