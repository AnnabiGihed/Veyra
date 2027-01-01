namespace Veyra.Persistence.EntityFrameworkCore.Features.Meals;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports meal preferences and plans.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class MealDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "meals";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var preferences = await dbContext.Set<MealPreferences>().AsNoTracking()
			.FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken)
			.ConfigureAwait(false);
		var plans = await dbContext.Set<MealPlan>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.Monday).ThenBy(row => row.Revision)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Preferences = preferences?.Details,
			preferences?.UnavailableIngredientIds,
			Plans = plans.Select(plan => new { plan.Monday, plan.Revision, plan.Status, plan.CreatedAtUtc, Meals = plan.Meals() }),
		};
	}
	#endregion
}
