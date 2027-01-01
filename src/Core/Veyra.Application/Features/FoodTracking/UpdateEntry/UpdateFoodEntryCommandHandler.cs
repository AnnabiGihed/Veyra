namespace Veyra.Application.Features.FoodTracking.UpdateEntry;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles a changed amount.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class UpdateFoodEntryCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodEntryRepository entries,
	IUnitOfWork unitOfWork)
	: ICommandHandler<UpdateFoodEntryCommand, FoodEntryView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodEntryView>> Handle(UpdateFoodEntryCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodEntryView>();
		}

		var entry = await entries.FindAsync(context.AccountId, new FoodEntryId(request.Id), cancellationToken).ConfigureAwait(false);
		if (entry is null)
		{
			return Result.Failure<FoodEntryView>(FoodEntryErrors.NotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != entry.Version)
		{
			return Result.Failure<FoodEntryView>(FoodEntryErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var changed = entry.ChangeQuantity(request.Quantity);
		if (changed.IsFailure)
		{
			return changed.ForwardFailure<FoodEntryView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? FoodEntryView.From(entry) : stored.ForwardFailure<FoodEntryView>();
	}
	#endregion
}
