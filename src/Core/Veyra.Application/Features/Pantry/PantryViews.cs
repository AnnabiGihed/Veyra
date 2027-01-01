namespace Veyra.Application.Features.Pantry;

using Veyra.Application.Features.Catalog;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names stored items for display.
/// </summary>
/// <param name="catalog">The catalogue.</param>
public sealed class PantryViews(CatalogReader catalog)
{
	#region Public Methods
	/// <summary>
	/// Shows items in the language of the person.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The views.</returns>
	public async Task<IReadOnlyList<PantryItemView>> ComposeAsync(AccountId accountId, IReadOnlyList<PantryItem> items, CancellationToken cancellationToken)
	{
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		return [.. items.Select(item => PantryItemView.From(item, ingredients, language))];
	}
	#endregion
}
