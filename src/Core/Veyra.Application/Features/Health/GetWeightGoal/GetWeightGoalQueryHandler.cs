namespace Veyra.Application.Features.Health.GetWeightGoal;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetWeightGoalQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The goals.</param>
public sealed class GetWeightGoalQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles)
	: IQueryHandler<GetWeightGoalQuery, WeightGoalView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<WeightGoalView>> Handle(GetWeightGoalQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<WeightGoalView>();
		}

		var goal = await profiles.FindGoalAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return goal is null
			? Result.Failure<WeightGoalView>(WeightGoalErrors.NotFound, ResultExceptionType.NotFound)
			: WeightGoalView.From(goal);
	}
	#endregion
}
