namespace Veyra.Domain.Tests.Features.Activity;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the single reschedule suggestion and the energy estimate.
/// </summary>
public sealed class ReschedulingTests
{
	#region Static Instances
	/// <summary>
	/// The Monday that starts the week of the tests.
	/// </summary>
	private static readonly DateOnly Monday = new(2027, 1, 4);
	#endregion

	#region Suggestion Tests
	/// <summary>
	/// Verifies that a missed slot is proposed for the next free day.
	/// </summary>
	[Fact]
	public void Suggest_MissedSlot_ProposesNextFreeDay()
	{
		var suggestion = Rescheduling.Suggest(new ActivityWeek([Plan(DayOfWeek.Monday), Plan(DayOfWeek.Tuesday)], [], []), Monday.AddDays(1));

		Assert.Equal(Monday, suggestion?.MissedOn);
		Assert.Equal(Monday.AddDays(2), suggestion?.SuggestedOn);
	}

	/// <summary>
	/// Verifies that a pause suppresses the suggestion.
	/// </summary>
	[Fact]
	public void Suggest_Paused_ReturnsNothing()
	{
		var pause = ActivityPause.Create(AccountId.New(), PauseReason.Sick, Monday, null).Value;

		Assert.Null(Rescheduling.Suggest(new ActivityWeek([Plan(DayOfWeek.Monday)], [], [pause]), Monday.AddDays(1)));
	}

	/// <summary>
	/// Verifies that a done activity, or one more than three days ago, leads to nothing.
	/// </summary>
	[Fact]
	public void Suggest_DoneOrOld_ReturnsNothing()
	{
		var plan = Plan(DayOfWeek.Monday);
		var entry = new SessionEntry(Monday, ActivityKind.Walk, 30, DateTimeOffset.UnixEpoch, MeasurementSource.Manual, null, plan.Id);
		var done = ActivitySession.Create(AccountId.New(), entry, null, DateTimeOffset.UnixEpoch).Value;

		Assert.Null(Rescheduling.Suggest(new ActivityWeek([plan], [done], []), Monday.AddDays(1)));
		Assert.Null(Rescheduling.Suggest(new ActivityWeek([plan], [], []), Monday.AddDays(4)));
	}
	#endregion

	#region Acceptance Tests
	/// <summary>
	/// Verifies that accepting moves one occurrence, keeps the weekly slot and ends the suggestions for that absence.
	/// </summary>
	[Fact]
	public void Accept_CurrentSuggestion_MovesOneOccurrence()
	{
		var plan = Plan(DayOfWeek.Monday);
		var week = new ActivityWeek([plan], [], []);
		var suggestion = Rescheduling.Suggest(week, Monday.AddDays(1))!; // A missed Monday always has a free day after it.

		var result = plan.Accept(suggestion, week, Monday.AddDays(1));

		Assert.True(result.IsSuccess);
		Assert.Equal(DayOfWeek.Monday, plan.Weekday);
		Assert.False(plan.OccursOn(Monday));
		Assert.True(plan.OccursOn(suggestion.SuggestedOn));
		Assert.True(plan.OccursOn(Monday.AddDays(7)));
		Assert.Null(Rescheduling.Suggest(week, Monday.AddDays(1)));
		Assert.Null(Rescheduling.Suggest(week, suggestion.SuggestedOn.AddDays(1)));
	}

	/// <summary>
	/// Verifies that a suggestion that no longer holds is refused.
	/// </summary>
	[Fact]
	public void Accept_StaleSuggestion_Fails()
	{
		var plan = Plan(DayOfWeek.Monday);
		var week = new ActivityWeek([plan], [], []);
		var suggestion = Rescheduling.Suggest(week, Monday.AddDays(1))!; // A missed Monday always has a free day after it.

		var result = plan.Accept(suggestion, week, Monday.AddDays(2));

		Assert.Equal("Activity.Reschedule.Stale", result.Error.Code);
		Assert.Null(plan.RescheduledTo);
	}
	#endregion

	#region Estimate Tests
	/// <summary>
	/// Verifies the energy of half an hour of walking.
	/// </summary>
	[Fact]
	public void Kcal_Walk_UsesMetabolicEquivalent() =>
		Assert.Equal(140, EnergyEstimate.Kcal(ActivityKind.Walk, 30, 80m, HealthPolicy.Draft));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a walking slot planned on the Monday.
	/// </summary>
	/// <param name="weekday">The weekday.</param>
	/// <returns>The slot.</returns>
	private static ActivityPlan Plan(DayOfWeek weekday) => ActivityPlan.Create(
		AccountId.New(),
		new ActivitySlot(weekday, ActivityAnchor.AfterWork, null, ActivityKind.Walk, 30, true, null, 0, 0),
		Monday).Value;
	#endregion
}
