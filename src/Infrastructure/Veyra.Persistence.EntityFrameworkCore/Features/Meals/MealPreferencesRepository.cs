namespace Veyra.Persistence.EntityFrameworkCore.Features.Meals;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Meals;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores meal preferences.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class MealPreferencesRepository(VeyraDbContext dbContext) : IMealPreferencesRepository
{
	#region IMealPreferencesRepository Implementation
	/// <inheritdoc />
	public async Task<MealPreferences?> FindAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<MealPreferences>().FindAsync([accountId], cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(MealPreferences preferences) => dbContext.Add(preferences);
	#endregion
}
