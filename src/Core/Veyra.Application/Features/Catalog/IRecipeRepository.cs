namespace Veyra.Application.Features.Catalog;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores recipes with their versions.
/// </summary>
public interface IRecipeRepository
{
	#region Methods
	/// <summary>
	/// Finds one recipe, whoever owns it; callers check who may see it.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked recipe, or null.</returns>
	Task<Recipe?> FindAsync(RecipeId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the shared recipes and the custom ones of a person, whatever their status.
	/// </summary>
	/// <param name="viewer">The person.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The recipes, read only.</returns>
	Task<IReadOnlyList<Recipe>> ListForAsync(AccountId viewer, CancellationToken cancellationToken);

	/// <summary>
	/// Searches recipes.
	/// </summary>
	/// <param name="search">The search.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>One page.</returns>
	Task<PageResult<Recipe>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of the entries an account created.
	/// </summary>
	/// <param name="owner">The account.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<Recipe>> ListOwnAsync(AccountId owner, int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether a recipe that was published, shared or custom, uses an ingredient.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when a version of such a recipe uses it, as a line or a substitute.</returns>
	Task<bool> IsIngredientUsedAsync(Guid ingredientId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the recipes everyone shares, whatever their status, without tracking them.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The shared recipes.</returns>
	Task<IReadOnlyList<Recipe>> ListSharedAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	void Add(Recipe recipe);

	/// <summary>
	/// Stages the removal of a custom recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	void Remove(Recipe recipe);
	#endregion
}
