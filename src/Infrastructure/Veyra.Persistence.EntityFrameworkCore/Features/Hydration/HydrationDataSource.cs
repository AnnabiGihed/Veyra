namespace Veyra.Persistence.EntityFrameworkCore.Features.Hydration;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Hydration;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the hydration data of an account to its export, without internal keys.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class HydrationDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "hydration";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var settings = await dbContext.Set<HydrationSettings>().AsNoTracking()
			.Where(row => row.Id == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var entries = await dbContext.Set<WaterEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Settings = settings.Select(row => row.ToDetails()),
			Entries = entries.OrderBy(row => row.ConsumedAtUtc).Select(row => new { row.ConsumedAtUtc, row.Date, row.AmountMl, row.Source }),
		};
	}
	#endregion
}
