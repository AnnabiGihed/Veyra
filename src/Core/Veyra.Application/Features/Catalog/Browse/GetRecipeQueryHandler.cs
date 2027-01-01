namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the reading of one recipe.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="catalog">The ingredients and language.</param>
public sealed class GetRecipeQueryHandler(IAccountContext context, IRecipeRepository recipes, CatalogReader catalog)
	: IQueryHandler<GetRecipeQuery, RecipeView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RecipeView>> Handle(GetRecipeQuery request, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(new RecipeId(request.Id), cancellationToken).ConfigureAwait(false);
		var isVisible = recipe is not null
			&& (recipe.OwnerAccountId == context.AccountId || (recipe.OwnerAccountId is null && recipe.Status == CatalogStatus.Published));
		if (!isVisible)
		{
			return Result.Failure<RecipeView>(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		return RecipeView.From(recipe!, ingredients, language); // A visible recipe exists.
	}
	#endregion
}
