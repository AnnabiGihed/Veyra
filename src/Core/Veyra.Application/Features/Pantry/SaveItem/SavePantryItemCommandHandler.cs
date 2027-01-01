namespace Veyra.Application.Features.Pantry.SaveItem;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SavePantryItemCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="views">The naming of items.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SavePantryItemCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IPantryRepository pantry,
	CatalogReader catalog,
	PantryViews views,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<SavePantryItemCommand, PantryItemView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PantryItemView>> Handle(SavePantryItemCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PantryItemView>();
		}

		if (request.Details.IngredientId is { } ingredientId
			&& !(await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false)).ContainsKey(ingredientId))
		{
			return Result.Failure<PantryItemView>(PantryErrors.IngredientUnknown);
		}

		var saved = request.Id is { } id
			? await ChangeAsync(new PantryItemId(id), request, cancellationToken).ConfigureAwait(false)
			: Add(request.Details);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<PantryItemView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (stored.IsFailure)
		{
			return stored.ForwardFailure<PantryItemView>();
		}

		var shown = await views.ComposeAsync(context.AccountId, [saved.Value], cancellationToken).ConfigureAwait(false);
		return shown[0];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages a new item.
	/// </summary>
	/// <param name="details">The item.</param>
	/// <returns>The item, or the reason it was refused.</returns>
	private Result<PantryItem> Add(PantryItemDetails details)
	{
		var created = PantryItem.Create(context.AccountId, details, AdjustmentReason.Corrected, clock.GetUtcNow());
		if (created.IsSuccess)
		{
			pantry.Add(created.Value);
		}

		return created;
	}

	/// <summary>
	/// Replaces an item of the account.
	/// </summary>
	/// <param name="id">The item.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The item, or the reason it was refused.</returns>
	private async Task<Result<PantryItem>> ChangeAsync(PantryItemId id, SavePantryItemCommand request, CancellationToken cancellationToken)
	{
		var item = await pantry.FindAsync(context.AccountId, id, cancellationToken).ConfigureAwait(false);
		if (item is null)
		{
			return Result.Failure<PantryItem>(PantryErrors.NotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != item.Version)
		{
			return Result.Failure<PantryItem>(PantryErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var changed = item.Change(request.Details, AdjustmentReason.Corrected, clock.GetUtcNow());
		return changed.IsSuccess ? item : changed.ForwardFailure<PantryItem>();
	}
	#endregion
}
