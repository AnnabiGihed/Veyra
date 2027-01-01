namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies revisions, stable identifiers and check-offs.
/// </summary>
public sealed class SchedulePlanTests
{
	#region Static Instances
	/// <summary>
	/// The instant the proposal is confirmed, the start of the Monday.
	/// </summary>
	private static readonly DateTimeOffset Now = PlanningExamples.Utc(PlanningExamples.Monday, 0, 0);
	#endregion

	#region Revision Tests
	/// <summary>
	/// Verifies that an unchanged revision keeps identifiers and completions and replaces its predecessor.
	/// </summary>
	[Fact]
	public void From_SameTimes_KeepsStableIdentifiersAndCompletion()
	{
		var shower = PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning);
		var days = new[] { PlanningExamples.Plan(PlanningExamples.Monday, tasks: [shower]) };
		var first = SchedulePlan.From(PlanningExamples.Proposal(days, Now), null, Now);
		first.SetCompletion(first.Occurrences.Single().StableId, true, Now);

		var second = SchedulePlan.From(PlanningExamples.Proposal(days, Now), first, Now);

		Assert.False(first.IsActive);
		Assert.Equal(2, second.Revision);
		Assert.Equal(first.Id, second.PredecessorId);
		Assert.Equal(first.Alarms.Single().StableId, second.Alarms.Single().StableId);
		Assert.Equal(first.Occurrences.Single().StableId, second.Occurrences.Single().StableId);
		Assert.Equal(Now, second.Occurrences.Single().CompletedAtUtc);
	}

	/// <summary>
	/// Verifies that moved times get new identifiers while a completion stays.
	/// </summary>
	[Fact]
	public void From_MovedTimes_GivesNewIdentifiersAndKeepsCompletion()
	{
		var shower = PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning);
		var first = SchedulePlan.From(PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday, tasks: [shower])], Now), null, Now);
		first.SetCompletion(first.Occurrences.Single().StableId, true, Now);
		var later = PlanningExamples.Settings() with { CommuteMinutes = 60 };

		var second = SchedulePlan.From(PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday, later, tasks: [shower])], Now), first, Now);

		Assert.NotEqual(first.Alarms.Single().StableId, second.Alarms.Single().StableId);
		Assert.NotEqual(first.Occurrences.Single().StableId, second.Occurrences.Single().StableId);
		Assert.NotNull(second.Occurrences.Single().CompletedAtUtc);
	}

	/// <summary>
	/// Verifies that an unknown occurrence is not found.
	/// </summary>
	[Fact]
	public void SetCompletion_UnknownOccurrence_Fails()
	{
		var plan = SchedulePlan.From(PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday)], Now), null, Now);

		Assert.Equal(ScheduleErrors.OccurrenceNotFound, plan.SetCompletion(Guid.CreateVersion7(), true, Now).Error);
	}
	#endregion

	#region Carried Day Tests
	/// <summary>
	/// Verifies that a day the new proposal does not reach back to keeps its alarm, task and completion.
	/// </summary>
	[Fact]
	public void From_ProposalStartsTomorrow_CarriesTodayUnchanged()
	{
		var shower = PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning);
		var monday = PlanningExamples.Plan(PlanningExamples.Monday, tasks: [shower]);
		var tuesday = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(1), tasks: [shower]);
		var first = SchedulePlan.From(PlanningExamples.Proposal([monday, tuesday], Now), null, Now);
		var done = first.Occurrences.Single(task => task.Date == monday.Date).StableId;
		first.SetCompletion(done, true, Now);
		var later = PlanningExamples.Utc(PlanningExamples.Monday, 10, 0);

		var second = SchedulePlan.From(PlanningExamples.Proposal([tuesday], later), first, later);

		Assert.Equal(monday.Date, second.FromDate);
		Assert.Equal([monday.Date, tuesday.Date], second.Days.Select(day => day.Date));
		Assert.Equal(first.Alarms.Single(alarm => alarm.Date == monday.Date).StableId, second.Alarms.Single(alarm => alarm.Date == monday.Date).StableId);
		var carried = second.Occurrences.Single(task => task.Date == monday.Date);
		Assert.Equal(done, carried.StableId);
		Assert.Equal(Now, carried.CompletedAtUtc);
		Assert.Equal(2, first.Alarms.Count);
	}

	/// <summary>
	/// Verifies that days before today in the zone of the plan stay only in the history.
	/// </summary>
	[Fact]
	public void From_DayOver_IsNotCarried()
	{
		var monday = PlanningExamples.Plan(PlanningExamples.Monday);
		var tuesday = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(1));
		var first = SchedulePlan.From(PlanningExamples.Proposal([monday, tuesday], Now), null, Now);

		// Half an hour before midnight in UTC is already the next day in Brussels.
		var later = PlanningExamples.Utc(PlanningExamples.Monday, 23, 30);

		var second = SchedulePlan.From(PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday.AddDays(2))], later), first, later);

		Assert.Equal(tuesday.Date, second.FromDate);
		Assert.Equal(2, second.Alarms.Count);
	}
	#endregion
}
