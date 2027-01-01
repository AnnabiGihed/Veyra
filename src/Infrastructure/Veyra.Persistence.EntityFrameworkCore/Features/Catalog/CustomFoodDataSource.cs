namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the foods and recipes a person made.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class CustomFoodDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "customFood";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var foods = await dbContext.Set<Food>().AsNoTracking()
			.Where(row => row.OwnerAccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var recipes = await dbContext.Set<Recipe>().AsNoTracking()
			.Where(row => row.OwnerAccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Foods = foods.Select(food => food.Details),
			Recipes = recipes.Select(recipe => new { Versions = recipe.Versions.OrderBy(version => version.Number).Select(version => version.Content) }),
		};
	}
	#endregion
}
