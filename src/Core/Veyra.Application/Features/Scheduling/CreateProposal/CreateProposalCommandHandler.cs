namespace Veyra.Application.Features.Scheduling.CreateProposal;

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
/// Purpose     : Handles <see cref="CreateProposalCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="reader">Reads the inputs of the planner.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="plans">The plan revisions.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateProposalCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	PlanningReader reader,
	IScheduleProposalRepository proposals,
	ISchedulePlanRepository plans,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<CreateProposalCommand, ProposalView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ProposalView>> Handle(CreateProposalCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<ProposalView>(gate.Error, gate.ResultExceptionType);
		}

		var now = clock.GetUtcNow();
		var zone = await reader.ZoneOfAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var today = DateOnly.FromDateTime(LocalTimeResolver.ToLocal(now, zone));
		var inputs = await reader.ReadAsync(context.AccountId, today, cancellationToken).ConfigureAwait(false);
		if (inputs is null)
		{
			return Result.Failure<ProposalView>(SleepProfileErrors.NotFound, ResultExceptionType.NotFound);
		}

		var start = inputs.Plan(today).WakeAtUtc <= now ? today.AddDays(1) : today;

		// Only confirmed proposals are history; the others would only keep a copy of private data.
		var unconfirmed = await proposals.ListUnconfirmedAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		foreach (var earlier in unconfirmed)
		{
			proposals.Remove(earlier);
		}

		var proposal = ScheduleProposal.Create(context.AccountId, inputs.Window(start), now);
		proposals.Add(proposal);
		var active = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<ProposalView>(saved.Error, saved.ResultExceptionType) : ProposalView.From(proposal, active, inputs.IncludesRoutines);
	}
	#endregion
}
