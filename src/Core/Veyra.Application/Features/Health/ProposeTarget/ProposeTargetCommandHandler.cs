namespace Veyra.Application.Features.Health.ProposeTarget;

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
/// Purpose     : Handles <see cref="ProposeTargetCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="targets">The targets.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class ProposeTargetCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	INutritionTargetRepository targets,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ProposeTargetCommand, TargetProposalView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TargetProposalView>> Handle(ProposeTargetCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<TargetProposalView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<TargetProposalView>();
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<TargetProposalView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var (candidate, _) = await reader.CalculateAsync(context.AccountId, inputs.Value, policy.Value, today, cancellationToken).ConfigureAwait(false);
		if (candidate.Outcome != TargetOutcome.Eligible)
		{
			return Unavailable(candidate);
		}

		foreach (var open in await targets.ListAsync(context.AccountId, TargetStatus.Proposed, cancellationToken).ConfigureAwait(false))
		{
			open.Supersede(clock.GetUtcNow());
		}

		var proposal = NutritionTarget.Propose(context.AccountId, candidate, inputs.Value.Inputs, today, clock.GetUtcNow());
		targets.Add(proposal);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure
			? saved.ForwardFailure<TargetProposalView>()
			: new TargetProposalView(candidate.Outcome, candidate.Reasons, candidate.PolicyVersion, candidate.IsReviewed, TargetView.From(proposal), null);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the answer without numbers.
	/// </summary>
	/// <param name="candidate">The candidate.</param>
	/// <returns>The reasons with advice.</returns>
	private static TargetProposalView Unavailable(TargetCandidate candidate) => new(
		candidate.Outcome,
		candidate.Reasons,
		candidate.PolicyVersion,
		candidate.IsReviewed,
		null,
		AdviceFor(candidate));

	/// <summary>
	/// Chooses what to tell a person who gets no number.
	/// </summary>
	/// <param name="candidate">The refused candidate.</param>
	/// <returns>The advice.</returns>
	private static string AdviceFor(TargetCandidate candidate)
	{
		if (candidate.Reasons.Contains(TargetReason.GuidanceOutsideBounds))
		{
			return "The guidance limits do not fit the current profile. Ask the professional.";
		}

		return candidate.Outcome == TargetOutcome.Ineligible
			? "Consult a recognized dietitian or a doctor for personal targets."
			: "Change the goal, or discuss it with a recognized dietitian.";
	}
	#endregion
}
