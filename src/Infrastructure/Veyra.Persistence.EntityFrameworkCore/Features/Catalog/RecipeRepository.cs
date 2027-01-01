namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores recipes with their versions.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class RecipeRepository(VeyraDbContext dbContext) : IRecipeRepository
{
	#region IRecipeRepository Implementation
	/// <inheritdoc />
	public Task<Recipe?> FindAsync(RecipeId id, CancellationToken cancellationToken) =>
		dbContext.Set<Recipe>().FirstOrDefaultAsync(row => row.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<Recipe>> ListForAsync(AccountId viewer, CancellationToken cancellationToken) =>
		await dbContext.Set<Recipe>().AsNoTracking()
			.Where(row => row.OwnerAccountId == null || row.OwnerAccountId == viewer)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<PageResult<Recipe>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(search);
		var found = dbContext.Set<Recipe>().AsNoTracking();
		if (search.Viewer is { } viewer)
		{
			found = found.Where(row => row.OwnerAccountId == viewer || (row.OwnerAccountId == null && row.Status == CatalogStatus.Published));
		}
		else
		{
			found = found.Where(row => row.OwnerAccountId == null);
			if (search.Status is { } status)
			{
				found = found.Where(row => row.Status == status);
			}
		}

		if (!string.IsNullOrWhiteSpace(search.Term))
		{
			var term = search.Term.Trim().ToUpperInvariant();
			found = found.Where(row => row.SearchText.Contains(term));
		}

		return found.OrderBy(row => row.SearchText).ThenBy(row => row.Id).PageAsync(search, cancellationToken);
	}

	/// <inheritdoc />
	public Task<PageResult<Recipe>> ListOwnAsync(AccountId owner, int page, int pageSize, CancellationToken cancellationToken) =>
		dbContext.Set<Recipe>().AsNoTracking()
			.Where(row => row.OwnerAccountId == owner)
			.OrderBy(row => row.SearchText).ThenBy(row => row.Id)
			.PageAsync(new CatalogSearch(null, null, owner, page, pageSize), cancellationToken);

	/// <inheritdoc />
	public async Task<bool> IsIngredientUsedAsync(Guid ingredientId, CancellationToken cancellationToken)
	{
		// The lines are stored as JSON and ingredient units change rarely, so they are searched in memory.
		var used = dbContext.Set<Recipe>().AsNoTracking()
			.Where(row => row.Status != CatalogStatus.Draft || row.OwnerAccountId != null)
			.AsAsyncEnumerable();
		await foreach (var recipe in used.WithCancellation(cancellationToken).ConfigureAwait(false))
		{
			if (recipe.Versions.Any(version => version.Content.AllIngredientIds().Contains(ingredientId)))
			{
				return true;
			}
		}

		return false;
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Recipe>> ListSharedAsync(CancellationToken cancellationToken) =>
		await dbContext.Set<Recipe>().AsNoTracking().Where(row => row.OwnerAccountId == null).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(Recipe recipe) => dbContext.Add(recipe);

	/// <inheritdoc />
	public void Remove(Recipe recipe) => dbContext.Remove(recipe);
	#endregion
}
