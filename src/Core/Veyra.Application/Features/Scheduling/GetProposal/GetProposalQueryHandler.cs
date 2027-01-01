namespace Veyra.Application.Features.Scheduling.GetProposal;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetProposalQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class GetProposalQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IScheduleProposalRepository proposals,
	ISchedulePlanRepository plans)
	: IQueryHandler<GetProposalQuery, ProposalView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ProposalView>> Handle(GetProposalQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<ProposalView>(gate.Error, gate.ResultExceptionType);
		}

		var proposal = await proposals.FindAsync(context.AccountId, new ScheduleProposalId(request.Id), cancellationToken).ConfigureAwait(false);
		if (proposal is null)
		{
			return Result.Failure<ProposalView>(ScheduleErrors.ProposalNotFound, ResultExceptionType.NotFound);
		}

		var active = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var routines = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		return ProposalView.From(proposal, active, routines.IsSuccess);
	}
	#endregion
}
