namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the history of imports in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ImportRunRepository(VeyraDbContext dbContext) : IImportRunRepository
{
	#region IImportRunRepository Implementation
	/// <inheritdoc />
	public Task<ImportRun?> FindAsync(ImportRunId id, CancellationToken cancellationToken) =>
		dbContext.Set<ImportRun>().FirstOrDefaultAsync(run => run.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<ImportRun>> ListByStateAsync(ImportState state, CancellationToken cancellationToken) =>
		await dbContext.Set<ImportRun>()
			.Where(run => run.State == state)
			.OrderBy(run => run.StartedAtUtc).ThenBy(run => run.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void DiscardStagedChanges() => dbContext.ChangeTracker.Clear();

	/// <inheritdoc />
	public Task<int> CountFailuresSinceSuccessAsync(string source, CancellationToken cancellationToken)
	{
		var runs = dbContext.Set<ImportRun>().Where(run => run.Source == source);
		return runs.CountAsync(
			run => run.State == ImportState.Failed
				&& !runs.Any(success => success.State == ImportState.Succeeded && success.StartedAtUtc > run.StartedAtUtc),
			cancellationToken);
	}

	/// <inheritdoc />
	public async Task<PageResult<ImportRun>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
	{
		var total = await dbContext.Set<ImportRun>().CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await dbContext.Set<ImportRun>().AsNoTracking()
			.OrderByDescending(run => run.StartedAtUtc).ThenBy(run => run.Id)
			.Skip((page - 1) * pageSize).Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<ImportRun>(items, page, pageSize, total);
	}

	/// <inheritdoc />
	public void Add(ImportRun run) => dbContext.Add(run);
	#endregion
}
