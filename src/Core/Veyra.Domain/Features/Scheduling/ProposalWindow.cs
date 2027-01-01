namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the result of a calculation before it becomes a proposal.
/// </summary>
/// <param name="ZoneId">The home zone.</param>
/// <param name="Days">The days in date order; at least one.</param>
/// <param name="Inputs">The versions of the inputs.</param>
public sealed record ProposalWindow(string ZoneId, IReadOnlyList<DayPlan> Days, ProposalInputs Inputs);
