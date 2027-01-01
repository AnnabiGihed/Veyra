namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores ingredients.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class IngredientRepository(VeyraDbContext dbContext) : IIngredientRepository
{
	#region IIngredientRepository Implementation
	/// <inheritdoc />
	public Task<Ingredient?> FindAsync(IngredientId id, CancellationToken cancellationToken) =>
		dbContext.Set<Ingredient>().FirstOrDefaultAsync(row => row.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<Ingredient>> ListAllAsync(CancellationToken cancellationToken) =>
		await dbContext.Set<Ingredient>().AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<Ingredient>> ListPublishedByIdsAsync(IReadOnlyList<IngredientId> ids, CancellationToken cancellationToken) =>
		await dbContext.Set<Ingredient>().AsNoTracking()
			.Where(row => row.Status == CatalogStatus.Published && ids.Contains(row.Id))
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<PageResult<Ingredient>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(search);
		var found = dbContext.Set<Ingredient>().AsNoTracking();
		if (search.Status is { } status)
		{
			found = found.Where(row => row.Status == status);
		}

		if (!string.IsNullOrWhiteSpace(search.Term))
		{
			var term = search.Term.Trim().ToUpperInvariant();
			found = found.Where(row => row.SearchText.Contains(term));
		}

		return found.OrderBy(row => row.SearchText).ThenBy(row => row.Id).PageAsync(search, cancellationToken);
	}

	/// <inheritdoc />
	public void Add(Ingredient ingredient) => dbContext.Add(ingredient);
	#endregion
}
