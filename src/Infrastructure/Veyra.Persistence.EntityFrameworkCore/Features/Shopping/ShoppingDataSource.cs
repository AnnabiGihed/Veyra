namespace Veyra.Persistence.EntityFrameworkCore.Features.Shopping;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the shopping choices and lists.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ShoppingDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "shopping";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var preferences = await dbContext.Set<ShoppingPreferences>().AsNoTracking()
			.FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken)
			.ConfigureAwait(false);
		var lists = await dbContext.Set<ShoppingList>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.CreatedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var lines = lists.SelectMany(list => list.Lines).ToList();
		var named = lines.Select(line => line.ReplacedIngredientId).OfType<Guid>().Concat(lists.SelectMany(list => list.Dismissed).Select(need => need.IngredientId));
		var replaced = await IngredientNamesAsync(named, cancellationToken).ConfigureAwait(false);
		var chosen = await ChosenProductNamesAsync(lines, cancellationToken).ConfigureAwait(false);
		return new
		{
			Preferences = preferences?.Details,
			Lists = lists.Select(list => new
			{
				list.From,
				list.To,
				list.Status,
				list.ActualTotalEur,
				list.CreatedAtUtc,
				list.ClosedAtUtc,
				Removed = list.Dismissed.Select(need => new { Ingredient = replaced.GetValueOrDefault(need.IngredientId), need.ToBuy, need.Unit }),
				Lines = list.Lines.Select(line => new
				{
					line.Name,
					line.Needed,
					line.ToBuy,
					line.GivenUp,
					line.Unit,
					line.IsChecked,
					line.ActualPriceEur,
					line.Edits,
					ChosenProduct = line.Edits.HasFlag(LineEdits.Product) && line.ProductId is { } product ? chosen.GetValueOrDefault(product) : null,
					ReplacedIngredient = line.ReplacedIngredientId is { } ingredient ? replaced.GetValueOrDefault(ingredient) : null,
				}),
			}),
		};
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names the ingredients the person replaced or removed, as the export must not hold bare identifiers.
	/// </summary>
	/// <param name="named">The ingredients to name.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The names by identifier.</returns>
	private async Task<IReadOnlyDictionary<Guid, LocalizedText>> IngredientNamesAsync(IEnumerable<Guid> named, CancellationToken cancellationToken)
	{
		var ids = named.Distinct().Select(id => new IngredientId(id)).ToList();
		var found = await dbContext.Set<Ingredient>().AsNoTracking()
			.Where(row => ids.Contains(row.Id))
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return found.ToDictionary(row => row.Id.Value, row => row.Details.Name);
	}

	/// <summary>
	/// Names the products the person chose.
	/// </summary>
	/// <param name="lines">The lines.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The names by identifier.</returns>
	private async Task<IReadOnlyDictionary<Guid, string>> ChosenProductNamesAsync(IReadOnlyList<ShoppingLine> lines, CancellationToken cancellationToken)
	{
		var ids = lines.Where(line => line.Edits.HasFlag(LineEdits.Product)).Select(line => line.ProductId).OfType<Guid>().Distinct().Select(id => new ProductId(id)).ToList();
		var found = await dbContext.Set<Product>().AsNoTracking()
			.Where(row => ids.Contains(row.Id))
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return found.ToDictionary(row => row.Id.Value, row => row.Name);
	}
	#endregion
}
