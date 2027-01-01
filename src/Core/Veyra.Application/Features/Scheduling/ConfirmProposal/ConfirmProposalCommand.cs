namespace Veyra.Application.Features.Scheduling.ConfirmProposal;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns a reviewed proposal into the plan in force.
/// </summary>
/// <param name="Id">The proposal.</param>
/// <param name="Confirmation">What the person reviewed.</param>
public sealed record ConfirmProposalCommand(Guid Id, ProposalConfirmation Confirmation) : ICommand<PlanView>;
