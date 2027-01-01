namespace Veyra.Application.Features.FoodTracking.Search;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the food search.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="foods">The foods.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="catalog">The ingredients and language.</param>
public sealed class SearchFoodsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodRepository foods,
	IRecipeRepository recipes,
	CatalogReader catalog)
	: IQueryHandler<SearchFoodsQuery, FoodSearchView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodSearchView>> Handle(SearchFoodsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodSearchView>();
		}

		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var search = new CatalogSearch(request.Term, CatalogStatus.Published, context.AccountId, request.Page, request.PageSize);
		var foundFoods = await foods.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		var foundRecipes = await recipes.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return new FoodSearchView(
			foundFoods.Map(food => FoodItemView.From(food, language)),
			foundRecipes.Map(recipe => RecipeSummaryView.From(recipe, ingredients, language)));
	}
	#endregion
}
