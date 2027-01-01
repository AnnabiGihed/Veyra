namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies when a proposal can be confirmed.
/// </summary>
public sealed class ScheduleProposalTests
{
	#region Static Instances
	/// <summary>
	/// The instant the proposal is calculated and confirmed, the start of the Monday.
	/// </summary>
	private static readonly DateTimeOffset Now = PlanningExamples.Utc(PlanningExamples.Monday, 0, 0);

	/// <summary>
	/// The inputs of the examples.
	/// </summary>
	private static readonly ProposalInputs Inputs = new(1, "abc");
	#endregion

	#region Confirm Tests
	/// <summary>
	/// Verifies the normal confirmation.
	/// </summary>
	[Fact]
	public void Confirm_UnchangedOpenProposal_Succeeds()
	{
		var proposal = Create();

		var result = proposal.Confirm(new ProposalConfirmation(0, false), Inputs, Now);

		Assert.True(result.IsSuccess);
		Assert.Equal(ProposalStatus.Confirmed, proposal.Status);
		Assert.Equal(ScheduleErrors.ProposalNotOpen, proposal.Confirm(new ProposalConfirmation(1, false), Inputs, Now).Error);
	}

	/// <summary>
	/// Verifies that an expired proposal is refused at the limit.
	/// </summary>
	[Fact]
	public void Confirm_AfterLifetime_Fails()
	{
		var result = Create().Confirm(new ProposalConfirmation(0, false), Inputs, Now.Add(ScheduleProposal.Lifetime));

		Assert.Equal(ScheduleErrors.ProposalExpired, result.Error);
	}

	/// <summary>
	/// Verifies that another version and changed inputs are refused.
	/// </summary>
	[Fact]
	public void Confirm_StaleVersionOrInputs_Fails()
	{
		Assert.Equal(ScheduleErrors.ProposalVersionMismatch, Create().Confirm(new ProposalConfirmation(3, false), Inputs, Now).Error);
		Assert.Equal(ScheduleErrors.ProposalInputsChanged, Create().Confirm(new ProposalConfirmation(0, false), new ProposalInputs(2, "abc"), Now).Error);
	}

	/// <summary>
	/// Verifies that conflicts need acceptance.
	/// </summary>
	[Fact]
	public void Confirm_Conflicts_NeedAcceptance()
	{
		var settings = PlanningExamples.Settings() with { EarliestWake = new TimeOnly(9, 0) };
		var proposal = PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday, settings)], Now);

		Assert.Equal(ScheduleErrors.ConflictsNotAccepted, proposal.Confirm(new ProposalConfirmation(0, false), Inputs, Now).Error);
		Assert.True(proposal.Confirm(new ProposalConfirmation(0, true), Inputs, Now).IsSuccess);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a proposal of one ordinary day.
	/// </summary>
	/// <returns>The proposal.</returns>
	private static ScheduleProposal Create() => PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday)], Now);
	#endregion

	#region Stale Proposal Tests
	/// <summary>
	/// Verifies that a proposal whose first wake time has passed can no longer be confirmed, even after a day without one.
	/// </summary>
	[Fact]
	public void Confirm_FirstWakePassed_Fails()
	{
		var alarm = PlanningExamples.Plan(PlanningExamples.Monday);
		var silent = new DayPlan { Date = PlanningExamples.Monday.AddDays(-1) };
		var proposal = PlanningExamples.Proposal([silent, alarm], Now);
		var wake = alarm.WakeAtUtc.GetValueOrDefault();

		var result = proposal.Confirm(new ProposalConfirmation(0, false), Inputs, wake);

		Assert.Equal(ScheduleErrors.ProposalExpired, result.Error);
		Assert.True(proposal.Confirm(new ProposalConfirmation(0, false), Inputs, wake.AddMinutes(-1)).IsSuccess);
	}
	#endregion
}
