namespace Veyra.Application.Features.Health.DeleteWeightGoal;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteWeightGoalCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The goals.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteWeightGoalCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteWeightGoalCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteWeightGoalCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var goal = await profiles.FindGoalAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (goal is null)
		{
			return Result.Failure(WeightGoalErrors.NotFound, ResultExceptionType.NotFound);
		}

		profiles.Remove(goal);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
