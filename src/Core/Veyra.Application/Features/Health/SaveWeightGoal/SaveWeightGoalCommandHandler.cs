namespace Veyra.Application.Features.Health.SaveWeightGoal;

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
/// Purpose     : Handles <see cref="SaveWeightGoalCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="profiles">The goals.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveWeightGoalCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	IHealthProfileRepository profiles,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveWeightGoalCommand, WeightGoalView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<WeightGoalView>> Handle(SaveWeightGoalCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<WeightGoalView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<WeightGoalView>();
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<WeightGoalView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var details = new WeightGoalDetails(request.Kind, request.TargetWeightKg, request.TargetDate, inputs.Value.Latest.WeightKg, today);
		var feasible = GoalFeasibility.Check(details, inputs.Value.Profile.HeightCm, policy.Value.Policy);
		if (feasible.IsFailure)
		{
			return feasible.ForwardFailure<WeightGoalView>();
		}

		var goal = inputs.Value.Goal;
		if (goal is null)
		{
			goal = WeightGoal.Create(context.AccountId);
			profiles.Add(goal);
		}

		goal.Set(details);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<WeightGoalView>() : WeightGoalView.From(goal);
	}
	#endregion
}
