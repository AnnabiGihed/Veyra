namespace Veyra.Persistence.EntityFrameworkCore.Features.Shopping;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the shopping choices in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ShoppingPreferencesRepository(VeyraDbContext dbContext) : IShoppingPreferencesRepository
{
	#region IShoppingPreferencesRepository Implementation
	/// <inheritdoc />
	public Task<ShoppingPreferences?> FindAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<ShoppingPreferences>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public void Add(ShoppingPreferences preferences) => dbContext.Add(preferences);
	#endregion
}
