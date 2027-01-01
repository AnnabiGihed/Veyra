namespace Veyra.Persistence.EntityFrameworkCore.Features.Hydration;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Hydration;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Hydration;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="IHydrationRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class HydrationRepository(VeyraDbContext dbContext) : IHydrationRepository
{
	#region IHydrationRepository Implementation
	/// <inheritdoc />
	public Task<HydrationSettings?> FindSettingsAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<HydrationSettings>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<WaterEntry>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await dbContext.Set<WaterEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId && row.Date >= firstDate && row.Date <= lastDate)
			.OrderBy(row => row.ConsumedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<WaterEntry?> FindAsync(AccountId accountId, WaterEntryId id, CancellationToken cancellationToken) =>
		dbContext.Set<WaterEntry>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public void Add(WaterEntry entry) =>
		dbContext.Add(entry);

	/// <inheritdoc />
	public void Add(HydrationSettings settings) =>
		dbContext.Add(settings);

	/// <inheritdoc />
	public void Remove(WaterEntry entry) =>
		dbContext.Remove(entry);
	#endregion
}
