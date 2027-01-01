namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the recipe search.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="catalog">The ingredients and language.</param>
public sealed class BrowseRecipesQueryHandler(IAccountContext context, IRecipeRepository recipes, CatalogReader catalog)
	: IQueryHandler<BrowseRecipesQuery, PageResult<RecipeSummaryView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<RecipeSummaryView>>> Handle(BrowseRecipesQuery request, CancellationToken cancellationToken)
	{
		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var search = new CatalogSearch(request.Search, CatalogStatus.Published, context.AccountId, request.Page, request.PageSize);
		var page = await recipes.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return page.Map(recipe => RecipeSummaryView.From(recipe, ingredients, language));
	}
	#endregion
}
