namespace Veyra.Domain.Features.Scheduling;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of overrides, proposals, plans and their tasks.
/// </summary>
public static class ScheduleErrors
{
	#region Static Instances
	/// <summary>
	/// An override misses what its kind needs.
	/// </summary>
	public static readonly Error OverrideInvalid = new("Schedule.Override.Invalid", "An early or late start needs a start time; a disruption needs 1 to 240 extra minutes.");

	/// <summary>
	/// The date has no override.
	/// </summary>
	public static readonly Error OverrideNotFound = new("Schedule.Override.NotFound", "The date has no override.");

	/// <summary>
	/// The account has no such proposal.
	/// </summary>
	public static readonly Error ProposalNotFound = new("Schedule.Proposal.NotFound", "The proposal does not exist.");

	/// <summary>
	/// The proposal is older than a day.
	/// </summary>
	public static readonly Error ProposalExpired = new("Schedule.Proposal.Expired", "The proposal expired. Ask for a new one.");

	/// <summary>
	/// The proposal was already confirmed.
	/// </summary>
	public static readonly Error ProposalNotOpen = new("Schedule.Proposal.NotOpen", "The proposal is no longer open.");

	/// <summary>
	/// The proposal changed since it was read.
	/// </summary>
	public static readonly Error ProposalVersionMismatch = new("Schedule.Proposal.VersionMismatch", "The proposal changed in the meantime. Load it again.");

	/// <summary>
	/// The profile, routine, overrides or home zone changed after the proposal was made.
	/// </summary>
	public static readonly Error ProposalInputsChanged = new("Schedule.Proposal.InputsChanged", "Your settings changed. Ask for a new proposal.");

	/// <summary>
	/// The proposal has conflicts or clock changes that the person has not accepted.
	/// </summary>
	public static readonly Error ConflictsNotAccepted = new("Schedule.Conflicts.NotAccepted", "Review the conflicts and clock changes and accept them.");

	/// <summary>
	/// The account has no confirmed plan.
	/// </summary>
	public static readonly Error PlanNotFound = new("Schedule.Plan.NotFound", "There is no confirmed plan.");

	/// <summary>
	/// The plan does not cover the date.
	/// </summary>
	public static readonly Error DayNotFound = new("Schedule.Day.NotFound", "The confirmed plan does not cover this date.");

	/// <summary>
	/// The account has no such task occurrence.
	/// </summary>
	public static readonly Error OccurrenceNotFound = new("Schedule.Occurrence.NotFound", "The task occurrence does not exist.");

	/// <summary>
	/// The date lies too far from today to be changed.
	/// </summary>
	public static readonly Error OverrideDateOutOfRange = new("Schedule.Override.DateOutOfRange", "Choose a date from 31 days ago to 366 days ahead.");

	/// <summary>
	/// The occurrence belongs only to an earlier revision of the plan.
	/// </summary>
	public static readonly Error OccurrenceReplaced = new("Schedule.Occurrence.Replaced", "A newer plan replaced this task.");

	/// <summary>
	/// No alarm follows the given instant.
	/// </summary>
	public static readonly Error NoUpcomingAlarm = new("Schedule.Alarm.NotFound", "The confirmed plan has no alarm after this moment.");
	#endregion
}
