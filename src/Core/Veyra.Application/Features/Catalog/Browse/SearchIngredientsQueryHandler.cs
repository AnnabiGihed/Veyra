namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the ingredient search.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="ingredients">The ingredients.</param>
/// <param name="catalog">The language.</param>
public sealed class SearchIngredientsQueryHandler(IAccountContext context, IIngredientRepository ingredients, CatalogReader catalog)
	: IQueryHandler<SearchIngredientsQuery, PageResult<IngredientSummaryView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<IngredientSummaryView>>> Handle(SearchIngredientsQuery request, CancellationToken cancellationToken)
	{
		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var search = new CatalogSearch(request.Search, CatalogStatus.Published, context.AccountId, request.Page, request.PageSize);
		var page = await ingredients.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return page.Map(ingredient => IngredientSummaryView.From(ingredient, language));
	}
	#endregion
}
