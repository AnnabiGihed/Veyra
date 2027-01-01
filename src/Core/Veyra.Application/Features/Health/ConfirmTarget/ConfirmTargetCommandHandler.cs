namespace Veyra.Application.Features.Health.ConfirmTarget;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ConfirmTargetCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="targets">The targets.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmTargetCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	INutritionTargetRepository targets,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ConfirmTargetCommand, TargetView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TargetView>> Handle(ConfirmTargetCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<TargetView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<TargetView>();
		}

		var proposal = await targets.FindAsync(context.AccountId, new NutritionTargetId(request.Id), cancellationToken).ConfigureAwait(false);
		if (proposal is null)
		{
			return Result.Failure<TargetView>(NutritionTargetErrors.NotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure || !string.Equals(proposal.PolicyVersion, policy.Value.Policy.Version, StringComparison.Ordinal))
		{
			return Result.Failure<TargetView>(NutritionTargetErrors.InputsChanged, ResultExceptionType.Conflict);
		}

		var previous = await targets.ListAsync(context.AccountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var confirmed = proposal.Confirm(inputs.Value.Inputs, today, clock.GetUtcNow());
		if (confirmed.IsFailure)
		{
			return confirmed.ForwardFailure<TargetView>();
		}

		foreach (var old in previous)
		{
			old.Supersede(clock.GetUtcNow());
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<TargetView>() : TargetView.From(proposal);
	}
	#endregion
}
