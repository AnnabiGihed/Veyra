namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a proposal with its differences from the confirmed plan.
/// </summary>
/// <param name="Id">The identifier of the plan proposal.</param>
/// <param name="Version">The version to confirm.</param>
/// <param name="Status">The state.</param>
/// <param name="StartDate">The first date.</param>
/// <param name="ZoneId">The time zone the times are planned in.</param>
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
	IReadOnlyList<DayDifference> Differences);
