namespace Veyra.Persistence.EntityFrameworkCore.Features.FoodTracking;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.FoodTracking;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports logged food.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class FoodTrackingDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "foodTracking";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var entries = await dbContext.Set<FoodEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.ConsumedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new { Entries = entries.Select(FoodEntryView.From) };
	}
	#endregion
}
