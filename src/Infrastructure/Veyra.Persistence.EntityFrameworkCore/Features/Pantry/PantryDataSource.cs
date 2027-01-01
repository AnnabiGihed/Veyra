namespace Veyra.Persistence.EntityFrameworkCore.Features.Pantry;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Pantry;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the pantry.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class PantryDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "pantry";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var items = await dbContext.Set<PantryItem>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Items = items.Select(item => new
			{
				item.IngredientId,
				item.Name,
				item.Quantity,
				item.Unit,
				item.ExpiresOn,
				item.Storage,
				History = item.Adjustments.OrderBy(change => change.AtUtc).Select(change => new { change.Delta, change.Reason, change.AtUtc }),
			}),
		};
	}
	#endregion
}
