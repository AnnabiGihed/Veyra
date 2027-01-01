namespace Veyra.Application.Features.Retail;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the history of price imports.
/// </summary>
public interface IImportRunRepository
{
	#region Methods
	/// <summary>
	/// Finds a run.
	/// </summary>
	/// <param name="id">The run.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The run, or nothing.</returns>
	Task<ImportRun?> FindAsync(ImportRunId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the runs in one state, oldest first, tracked so that they can be ended or started.
	/// </summary>
	/// <param name="state">The state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The runs.</returns>
	Task<IReadOnlyList<ImportRun>> ListByStateAsync(ImportState state, CancellationToken cancellationToken);

	/// <summary>
	/// Forgets every change that was not saved, so that a failed write cannot break the save that closes a run.
	/// </summary>
	void DiscardStagedChanges();

	/// <summary>
	/// Counts the failed runs of a source since its last success.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The number of failures.</returns>
	Task<int> CountFailuresSinceSuccessAsync(string source, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of runs, the newest first.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<ImportRun>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Adds a run.
	/// </summary>
	/// <param name="run">The run.</param>
	void Add(ImportRun run);
	#endregion
}
