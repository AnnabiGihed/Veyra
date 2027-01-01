namespace Veyra.Application.Features.Scheduling.GetProposal;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads a proposal.
/// </summary>
/// <param name="Id">The proposal.</param>
public sealed record GetProposalQuery(Guid Id) : IQuery<ProposalView>;
