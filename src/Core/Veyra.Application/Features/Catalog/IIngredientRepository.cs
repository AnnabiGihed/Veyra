namespace Veyra.Application.Features.Catalog;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the shared ingredients.
/// </summary>
public interface IIngredientRepository
{
	#region Methods
	/// <summary>
	/// Finds one ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked ingredient, or null.</returns>
	Task<Ingredient?> FindAsync(IngredientId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists every ingredient, for recipes and the planner.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The ingredients, read only.</returns>
	Task<IReadOnlyList<Ingredient>> ListAllAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Lists the published ingredients among identifiers.
	/// </summary>
	/// <param name="ids">The identifiers.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The ingredients found, read only.</returns>
	Task<IReadOnlyList<Ingredient>> ListPublishedByIdsAsync(IReadOnlyList<IngredientId> ids, CancellationToken cancellationToken);

	/// <summary>
	/// Searches ingredients.
	/// </summary>
	/// <param name="search">The search.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>One page.</returns>
	Task<PageResult<Ingredient>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new ingredient.
	/// </summary>
	/// <param name="ingredient">The ingredient.</param>
	void Add(Ingredient ingredient);
	#endregion
}
