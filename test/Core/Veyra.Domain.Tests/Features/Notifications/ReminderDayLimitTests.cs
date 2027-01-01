namespace Veyra.Domain.Tests.Features.Notifications;

using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the limits hold over the whole day: past and settled proposals count, and clock changes keep
///               local days.
/// </summary>
public sealed class ReminderDayLimitTests
{
	#region Static Instances
	/// <summary>
	/// The home zone of the Belgian release.
	/// </summary>
	private static readonly TimeZoneInfo Brussels = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");

	/// <summary>
	/// The date whose reminders are planned.
	/// </summary>
	private static readonly DateOnly Day = new(2027, 1, 11);
	#endregion

	#region Whole Day Tests
	/// <summary>
	/// Verifies that neither passing time nor completing an item brings back a dropped reminder.
	/// </summary>
	/// <param name="isSettled">Whether the first item was completed.</param>
	/// <param name="hour">The hour now.</param>
	[Theory]
	[InlineData(true, 6)]
	[InlineData(false, 9)]
	[InlineData(true, 9)]
	public void Plan_PastOrSettled_StillCounts(bool isSettled, int hour)
	{
		var choices = NotificationSettingsDetails.Default with { DailyBudget = 1 };

		var plan = Plan(choices, At(Day, hour, 0), Candidate(At(Day, 8, 0), isSettled), Candidate(At(Day, 12, 0)));

		Assert.Empty(plan.Reminders);
		Assert.Equal(At(Day, 12, 0), Assert.Single(plan.Dropped).AtUtc);
	}

	/// <summary>
	/// Verifies that a settled item leaves its group without changing the identifier, and that a settled group disappears.
	/// </summary>
	[Fact]
	public void Plan_SettledItem_LeavesGroup()
	{
		var choices = NotificationSettingsDetails.Default with { Categories = [new CategoryPreference(ReminderCategory.Supplement, true, true)] };
		var first = Candidate(At(Day, 8, 0));
		var second = Candidate(At(Day, 8, 5));

		var open = Assert.Single(Plan(choices, At(Day, 7, 0), first, second).Reminders);
		var partly = Assert.Single(Plan(choices, At(Day, 7, 0), first with { IsSettled = true }, second).Reminders);
		var done = Plan(choices, At(Day, 7, 0), first with { IsSettled = true }, second with { IsSettled = true });

		Assert.Equal((open.Id, open.AtUtc), (partly.Id, partly.AtUtc));
		Assert.Equal(second.SubjectId, Assert.Single(partly.Items).SubjectId);
		Assert.Empty(done.Reminders);
	}
	#endregion

	#region Clock Change Tests
	/// <summary>
	/// Verifies the quiet hours on the nights the clock moves.
	/// </summary>
	/// <param name="month">The month of the change.</param>
	/// <param name="date">The day of the change.</param>
	[Theory]
	[InlineData(3, 28)]
	[InlineData(10, 31)]
	public void Plan_ClockChange_QuietHoursFollowLocalTime(int month, int date)
	{
		var day = new DateOnly(2027, month, date);
		ReminderCandidate[] candidates =
		[
			Candidate(At(day.AddDays(-1), 21, 59)),
			Candidate(At(day.AddDays(-1), 22, 0)),
			Candidate(At(day, 2, 30)),
			Candidate(At(day, 6, 59)),
			Candidate(At(day, 7, 0)),
		];

		var plan = Plan(NotificationSettingsDetails.Default, DateTimeOffset.MinValue, candidates);

		Assert.Equal([candidates[0].AtUtc, candidates[4].AtUtc], plan.Reminders.Select(reminder => reminder.AtUtc));
		Assert.All(plan.Dropped, drop => Assert.Equal(DropReason.QuietHours, drop.Reason));
		Assert.Equal(3, plan.Dropped.Count);
	}

	/// <summary>
	/// Verifies that a day of 23 or 25 hours has one budget of its own.
	/// </summary>
	/// <param name="month">The month of the change.</param>
	/// <param name="date">The day of the change.</param>
	[Theory]
	[InlineData(3, 28)]
	[InlineData(10, 31)]
	public void Plan_ClockChange_BudgetFollowsLocalDay(int month, int date)
	{
		var day = new DateOnly(2027, month, date);
		var choices = NotificationSettingsDetails.Default with { DailyBudget = 1, QuietFrom = null, QuietTo = null };

		var plan = Plan(
			choices,
			DateTimeOffset.MinValue,
			Candidate(At(day, 0, 30)),
			Candidate(At(day, 23, 30)),
			Candidate(At(day.AddDays(1), 0, 30)));

		Assert.Equal([At(day, 0, 30), At(day.AddDays(1), 0, 30)], plan.Reminders.Select(reminder => reminder.AtUtc));
		Assert.Equal(At(day, 23, 30), Assert.Single(plan.Dropped).AtUtc);
	}
	#endregion

	#region Skipped Hour Tests
	/// <summary>
	/// Verifies that two times inside the skipped hour, which become one instant, give one reminder with one identifier.
	/// </summary>
	/// <param name="isFirstSettled">Whether the first of the two is settled.</param>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void Plan_SkippedHour_KeepsOnePerSubjectAndInstant(bool isFirstSettled)
	{
		var day = new DateOnly(2027, 3, 28);
		var first = Candidate(At(day, 2, 15), isFirstSettled);
		var second = first with { AtUtc = At(day, 2, 45), IsSettled = false };
		var choices = NotificationSettingsDetails.Default with { QuietFrom = null, QuietTo = null };

		var plan = Plan(choices, DateTimeOffset.MinValue, first, second);

		Assert.Equal(At(day, 2, 15), At(day, 2, 45));
		Assert.Single(Assert.Single(plan.Reminders).Items);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the instant of a local time.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="hour">The hour.</param>
	/// <param name="minute">The minute.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset At(DateOnly date, int hour, int minute) =>
		LocalTimeResolver.Resolve(date.ToDateTime(new TimeOnly(hour, minute)), Brussels).AtUtc;

	/// <summary>
	/// Proposes a supplement reminder for a new subject.
	/// </summary>
	/// <param name="at">The instant.</param>
	/// <param name="isSettled">Whether it is settled.</param>
	/// <returns>The proposal.</returns>
	private static ReminderCandidate Candidate(DateTimeOffset at, bool isSettled = false) =>
		new(ReminderCategory.Supplement, at, Guid.CreateVersion7(), 0, "Code", null, isSettled);

	/// <summary>
	/// Plans proposals in the home zone.
	/// </summary>
	/// <param name="choices">The choices.</param>
	/// <param name="now">The current instant.</param>
	/// <param name="candidates">The proposals.</param>
	/// <returns>The plan.</returns>
	private static ReminderPlan Plan(NotificationSettingsDetails choices, DateTimeOffset now, params ReminderCandidate[] candidates) =>
		ReminderPlanner.Plan(candidates, new ReminderRules(choices, 0, Brussels, now));
	#endregion
}
