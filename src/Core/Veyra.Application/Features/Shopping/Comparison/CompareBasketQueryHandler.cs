namespace Veyra.Application.Features.Shopping.Comparison;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="CompareBasketQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="preferences">The shopping choices.</param>
/// <param name="stores">The stores.</param>
/// <param name="prices">The prices of stores.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="clock">The clock.</param>
public sealed class CompareBasketQueryHandler(
	IAccountContext context,
	ShoppingListAccess access,
	IShoppingPreferencesRepository preferences,
	IStoreRepository stores,
	StorePriceReader prices,
	CatalogReader catalog,
	TimeProvider clock)
	: IQueryHandler<CompareBasketQuery, BasketComparison>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<BasketComparison>> Handle(CompareBasketQuery request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<BasketComparison>();
		}

		var own = (await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false))?.Details ?? ShoppingPreferenceDetails.Default;
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		List<BasketLine> lines =
		[
			.. found.Value.Lines.Where(line => line.ToBuy > 0).Select(line => new BasketLine(
				line.StableId,
				line.IngredientId,
				line.ToBuy,
				line.Unit,
				line.IngredientId is { } id ? ingredients.GetValueOrDefault(id)?.GramsPerPiece : null)),
		];
		var preferred = await stores.ListByIdsAsync(own.StoreIds, cancellationToken).ConfigureAwait(false);
		var offers = await prices.ReadAsync(preferred, [.. lines.Select(line => line.IngredientId).OfType<Guid>().Distinct()], cancellationToken).ConfigureAwait(false);
		return BasketComparer.Compare(lines, offers, request.Channel ?? own.Channel, clock.GetUtcNow());
	}
	#endregion
}
