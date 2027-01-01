namespace Veyra.Application.Features.Health.RejectTarget;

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
/// Purpose     : Handles <see cref="RejectTargetCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="targets">The targets.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class RejectTargetCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	INutritionTargetRepository targets,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<RejectTargetCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(RejectTargetCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var proposal = await targets.FindAsync(context.AccountId, new NutritionTargetId(request.Id), cancellationToken).ConfigureAwait(false);
		if (proposal is null)
		{
			return Result.Failure(NutritionTargetErrors.NotFound, ResultExceptionType.NotFound);
		}

		var rejected = proposal.Reject(clock.GetUtcNow());
		return rejected.IsFailure ? rejected : await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
