namespace Veyra.Application.Features.Scheduling.CreateProposal;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calculates a new proposal and removes the ones that were not confirmed.
/// </summary>
public sealed record CreateProposalCommand() : ICommand<ProposalView>;
