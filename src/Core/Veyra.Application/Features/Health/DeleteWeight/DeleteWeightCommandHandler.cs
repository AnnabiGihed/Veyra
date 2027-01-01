namespace Veyra.Application.Features.Health.DeleteWeight;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteWeightCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="weights">The weights.</param>
/// <param name="review">Withdraws targets the remaining weights rule out.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteWeightCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IWeightRepository weights,
	TargetEligibilityReview review,
	DeletedImports deletedImports,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteWeightCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteWeightCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var entry = await weights.FindAsync(context.AccountId, new WeightEntryId(request.Id), cancellationToken).ConfigureAwait(false);
		if (entry is null)
		{
			return Result.Failure(WeightErrors.NotFound, ResultExceptionType.NotFound);
		}

		weights.Remove(entry);
		if (entry.Source == MeasurementSource.HealthConnect)
		{
			deletedImports.Remember(context.AccountId, ImportedRecordKind.Weight, entry.SourceId);
		}

		await review.ReviewAsync(context.AccountId, new HealthChange(RemovedWeight: entry.Id), cancellationToken).ConfigureAwait(false);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
