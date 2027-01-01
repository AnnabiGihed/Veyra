namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores overrides in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class DayOverrideRepository(VeyraDbContext dbContext) : IDayOverrideRepository
{
	#region IDayOverrideRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<DayOverride>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await dbContext.Set<DayOverride>().AsNoTracking()
			.Where(change => change.AccountId == accountId && change.Date >= firstDate && change.Date <= lastDate)
			.OrderBy(change => change.Date)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<DayOverride?> FindAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) =>
		dbContext.Set<DayOverride>().FirstOrDefaultAsync(change => change.AccountId == accountId && change.Date == day, cancellationToken);

	/// <inheritdoc />
	public void Add(DayOverride dayOverride) => dbContext.Add(dayOverride);

	/// <inheritdoc />
	public void Remove(DayOverride dayOverride) => dbContext.Remove(dayOverride);
	#endregion
}
