namespace Veyra.Application.Features.Scheduling.ConfirmProposal;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ConfirmProposalCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="reader">Reads the inputs of the planner.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="plans">The plan revisions.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmProposalCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	PlanningReader reader,
	IScheduleProposalRepository proposals,
	ISchedulePlanRepository plans,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ConfirmProposalCommand, PlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PlanView>> Handle(ConfirmProposalCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<PlanView>(gate.Error, gate.ResultExceptionType);
		}

		var proposal = await proposals.FindAsync(context.AccountId, new ScheduleProposalId(request.Id), cancellationToken).ConfigureAwait(false);
		if (proposal is null)
		{
			return Result.Failure<PlanView>(ScheduleErrors.ProposalNotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, proposal.StartDate, cancellationToken).ConfigureAwait(false);
		if (inputs is null)
		{
			return Result.Failure<PlanView>(SleepProfileErrors.NotFound, ResultExceptionType.NotFound);
		}

		var now = clock.GetUtcNow();
		var confirmed = proposal.Confirm(request.Confirmation, inputs.Versions(proposal.StartDate), now);
		if (confirmed.IsFailure)
		{
			return Result.Failure<PlanView>(confirmed.Error, confirmed.ResultExceptionType);
		}

		var active = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var plan = SchedulePlan.From(proposal, active, now);
		plans.Add(plan);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<PlanView>(saved.Error, saved.ResultExceptionType) : PlanView.From(plan, inputs.IncludesRoutines);
	}
	#endregion
}
