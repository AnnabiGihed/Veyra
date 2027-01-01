namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="IWeightRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class WeightRepository(VeyraDbContext dbContext) : IWeightRepository
{
	#region IWeightRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<WeightEntry>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await dbContext.Set<WeightEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId && row.Date >= firstDate && row.Date <= lastDate)
			.OrderBy(row => row.Date).ThenBy(row => row.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<WeightEntry?> FindLatestAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<WeightEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.OrderByDescending(row => row.Date).ThenBy(row => row.Source).ThenByDescending(row => row.Id)
			.FirstOrDefaultAsync(cancellationToken);

	/// <inheritdoc />
	public Task<WeightEntry?> FindLatestExceptAsync(AccountId accountId, WeightEntryId excluded, CancellationToken cancellationToken) =>
		dbContext.Set<WeightEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId && row.Id != excluded)
			.OrderByDescending(row => row.Date).ThenBy(row => row.Source).ThenByDescending(row => row.Id)
			.FirstOrDefaultAsync(cancellationToken);

	/// <inheritdoc />
	public Task<WeightEntry?> FindAsync(AccountId accountId, WeightEntryId id, CancellationToken cancellationToken) =>
		dbContext.Set<WeightEntry>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public Task<WeightEntry?> FindBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken) =>
		dbContext.Set<WeightEntry>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.SourceId == sourceId, cancellationToken);

	/// <inheritdoc />
	public Task<bool> HasManualAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) =>
		dbContext.Set<WeightEntry>().AnyAsync(row => row.AccountId == accountId && row.Date == day && row.Source == MeasurementSource.Manual, cancellationToken);

	/// <inheritdoc />
	public void Add(WeightEntry entry) =>
		dbContext.Add(entry);

	/// <inheritdoc />
	public void Remove(WeightEntry entry) =>
		dbContext.Remove(entry);
	#endregion
}
