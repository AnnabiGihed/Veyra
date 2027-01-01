namespace Veyra.Application.Features.Shopping;

using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Retail;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the products and substitutes of a list for display, judged by what the person may have now.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="safety">The dietary rules of the person.</param>
public sealed class ShoppingViews(IProductRepository products, CatalogReader catalog, ShoppingSafety safety)
{
	#region Constants
	/// <summary>
	/// The decimals of a shown pack content.
	/// </summary>
	private const int ShownDecimals = 3;
	#endregion

	#region Public Methods
	/// <summary>
	/// Shows a list.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The view; only substitutes the person may have are offered.</returns>
	public async Task<ShoppingListView> ComposeAsync(ShoppingList list, AccountId accountId, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(list);
		var sold = await products.ListByIdsAsync([.. list.Lines.Select(line => line.ProductId).OfType<Guid>()], cancellationToken).ConfigureAwait(false);
		var names = sold.ToDictionary(product => product.Id.Value, product => product.Name);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		var check = await safety.CheckAsync(accountId, cancellationToken).ConfigureAwait(false);
		IngredientNameView Name(Guid id) => new(id, ingredients.TryGetValue(id, out var found) ? found.Name.For(language) : string.Empty);
		return new ShoppingListView(
			list.Id.Value,
			list.From,
			list.To,
			list.Revision,
			list.Version,
			list.Status,
			list.ActualTotalEur,
			[
				.. list.Lines.OrderBy(line => line.Aisle).ThenBy(line => line.Name, StringComparer.Ordinal).Select(line => new ShoppingLineView(
					line.StableId,
					line.IsManual,
					line.IngredientId,
					line.Name,
					line.Needed,
					line.FromStock,
					line.ToBuy,
					line.Unit,
					line.ProductId,
					line.ProductId is { } productId ? names.GetValueOrDefault(productId) : null,
					line.PackQuantity is { } size ? Math.Round(size, ShownDecimals) : null,
					line.Packs,
					line.Aisle,
					[.. line.SubstituteIds.Where(id => id != line.IngredientId && check.Allows(id)).Select(Name)],
					line.IsChecked,
					line.ActualPriceEur,
					line.ReplacedIngredientId is { } replaced ? Name(replaced) : null,
					line.IngredientId is { } own && !check.Allows(own))),
			]);
	}
	#endregion
}
