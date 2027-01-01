namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a proposal with its differences from the confirmed plan.
/// </summary>
/// <param name="Id">The identifier of the plan proposal.</param>
/// <param name="Version">The version to confirm.</param>
/// <param name="Status">The state.</param>
/// <param name="StartDate">The first date.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="CreatedAtUtc">The calculation.</param>
/// <param name="ExpiresAtUtc">The last moment to confirm.</param>
/// <param name="NeedsAcceptance">Whether conflicts or clock changes need acceptance.</param>
/// <param name="Days">The proposed days.</param>
/// <param name="Differences">The differences per day.</param>
public sealed record ProposalView(
	Guid Id,
	int Version,
	ProposalStatus Status,
	DateOnly StartDate,
	string ZoneId,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset ExpiresAtUtc,
	bool NeedsAcceptance,
	IReadOnlyList<DayPlan> Days,
	IReadOnlyList<DayDifference> Differences)
{
	#region Factory Methods
	/// <summary>
	/// Describes a proposal against the revision in force.
	/// </summary>
	/// <param name="proposal">The proposal.</param>
	/// <param name="active">The revision in force, or <see langword="null"/>.</param>
	/// <param name="withRoutines">Whether the routines are on; without them nothing of the tasks is shown.</param>
	/// <returns>The view.</returns>
	public static ProposalView From(ScheduleProposal proposal, SchedulePlan? active, bool withRoutines)
	{
		ArgumentNullException.ThrowIfNull(proposal);
		return new ProposalView(
			proposal.Id.Value,
			proposal.Version,
			proposal.Status,
			proposal.StartDate,
			proposal.ZoneId,
			proposal.CreatedAtUtc,
			proposal.ExpiresAtUtc,
			proposal.NeedsAcceptance,
			withRoutines ? proposal.Days : [.. proposal.Days.Select(day => day.WithoutRoutines())],
			DayDifference.Between(proposal.Days, active?.Days ?? []));
	}
	#endregion
}
