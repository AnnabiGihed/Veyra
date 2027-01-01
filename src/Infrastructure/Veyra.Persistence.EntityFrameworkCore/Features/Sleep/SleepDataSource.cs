namespace Veyra.Persistence.EntityFrameworkCore.Features.Sleep;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the sleep profile and the logged nights.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class SleepDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "sleep";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var profile = await dbContext.Set<SleepProfile>().AsNoTracking()
			.FirstOrDefaultAsync(stored => stored.Id == accountId, cancellationToken)
			.ConfigureAwait(false);
		var logs = await dbContext.Set<SleepLog>().AsNoTracking()
			.Where(log => log.AccountId == accountId)
			.OrderBy(log => log.Date)
			.Select(log => new { log.Date, log.BedAtUtc, log.WokeAtUtc, log.Source, log.SourceId, log.Quality })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new { profile = profile?.ToSettings(), logs };
	}
	#endregion
}
