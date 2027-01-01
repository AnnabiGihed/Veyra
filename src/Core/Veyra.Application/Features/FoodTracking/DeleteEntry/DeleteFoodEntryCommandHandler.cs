namespace Veyra.Application.Features.FoodTracking.DeleteEntry;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the deletion of an entry.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteFoodEntryCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodEntryRepository entries,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteFoodEntryCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteFoodEntryCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var entry = await entries.FindAsync(context.AccountId, new FoodEntryId(request.Id), cancellationToken).ConfigureAwait(false);
		if (entry is null)
		{
			return Result.Failure(FoodEntryErrors.NotFound, ResultExceptionType.NotFound);
		}

		entries.Remove(entry);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
