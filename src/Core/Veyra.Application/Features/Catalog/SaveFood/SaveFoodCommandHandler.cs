namespace Veyra.Application.Features.Catalog.SaveFood;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the saving of a food.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="foods">The foods.</param>
/// <param name="audit">The audit log.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveFoodCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodRepository foods,
	IAuditTrail audit,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveFoodCommand, FoodRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodRecordView>> Handle(SaveFoodCommand request, CancellationToken cancellationToken)
	{
		var owner = request.IsCustom ? context.AccountId : null;
		if (owner is not null)
		{
			var gate = await featureGate.EnsureActiveAsync(owner, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
			if (gate.IsFailure)
			{
				return gate.ForwardFailure<FoodRecordView>();
			}
		}

		var saved = request.Id is { } id
			? await ChangeAsync(new FoodId(id), owner, request, cancellationToken).ConfigureAwait(false)
			: Food.Create(request.Details, owner);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<FoodRecordView>();
		}

		return await StoreAsync(saved.Value, request.Id is null, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the barcode, records a staff change and saves.
	/// </summary>
	/// <param name="food">The food.</param>
	/// <param name="isNew">Whether it was just created.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored food, or the failure.</returns>
	private async Task<Result<FoodRecordView>> StoreAsync(Food food, bool isNew, CancellationToken cancellationToken)
	{
		if (food.Barcode is { } barcode
			&& await foods.IsBarcodeTakenAsync(barcode, food.OwnerAccountId, food.Id, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<FoodRecordView>(CatalogErrors.BarcodeTaken, ResultExceptionType.Conflict);
		}

		if (isNew)
		{
			foods.Add(food);
		}

		if (food.OwnerAccountId is null)
		{
			audit.Record(isNew ? "catalog.food.create" : "catalog.food.update", nameof(Food), food.Id.Value);
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? FoodRecordView.From(food) : stored.ForwardFailure<FoodRecordView>();
	}

	/// <summary>
	/// Changes a stored food of the same owner.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="owner">The owner, or null for a shared food.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The food, or the failure.</returns>
	private async Task<Result<Food>> ChangeAsync(FoodId id, AccountId? owner, SaveFoodCommand request, CancellationToken cancellationToken)
	{
		var food = await foods.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (food is null || food.OwnerAccountId != owner)
		{
			return Result.Failure<Food>(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != food.Version)
		{
			return Result.Failure<Food>(CatalogErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = food.Update(request.Details);
		return updated.IsSuccess ? food : updated.ForwardFailure<Food>();
	}
	#endregion
}
