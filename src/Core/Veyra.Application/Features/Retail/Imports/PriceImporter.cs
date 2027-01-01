namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Runs one import of one source and records how it went.
/// </summary>
/// <param name="sources">The price sources this host knows.</param>
/// <param name="grants">Says which sources may be imported.</param>
/// <param name="runs">The history of imports.</param>
/// <param name="stores">The chains and stores prices are matched to.</param>
/// <param name="products">The barcodes prices are matched to.</param>
/// <param name="writer">Stores a batch of prices.</param>
/// <param name="unitOfWork">Saves the state of a run.</param>
/// <param name="clock">Tells when a run starts and ends, and the day a grant is checked for.</param>
public sealed class PriceImporter(
	IEnumerable<IPriceSource> sources,
	ISourceGrantRepository grants,
	IImportRunRepository runs,
	IStoreRepository stores,
	IProductRepository products,
	PriceBatchWriter writer,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
{
	#region Constants
	/// <summary>
	/// The key under which an interrupting exception carries the type of a failure to close its run.
	/// </summary>
	public const string CloseFailureKey = "Veyra.Import.CloseFailure";

	/// <summary>
	/// The number of prices stored and saved together.
	/// </summary>
	private const int BatchSize = 500;
	#endregion

	#region Public Methods
	/// <summary>
	/// Imports one part of a source now.
	/// </summary>
	/// <param name="sourceName">The name of a known source.</param>
	/// <param name="partition">The part of the source, one that it lists.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// The run, succeeded or failed; or a failure with <c>Retail.Import.SourceUnknown</c> (not found),
	/// <c>Retail.Import.NotGranted</c> or <c>Retail.Import.AlreadyRunning</c> (conflict). A refused grant is recorded as a failed run.
	/// </returns>
	public async Task<Result<ImportRun>> RunAsync(string sourceName, string partition, CancellationToken cancellationToken)
	{
		var source = Find(sourceName, partition);
		if (source is null)
		{
			return Result.Failure<ImportRun>(RetailErrors.SourceUnknown, ResultExceptionType.NotFound);
		}

		await CloseAbandonedAsync(cancellationToken).ConfigureAwait(false);
		var attempt = await runs.CountFailuresSinceSuccessAsync(source.Name, cancellationToken).ConfigureAwait(false) + 1;
		var run = ImportRun.Start(source.Name, partition, attempt, clock.GetUtcNow());
		if (!await IsGrantedAsync(source, cancellationToken).ConfigureAwait(false))
		{
			run.Fail(RetailErrors.ImportNotGranted.Code, new PriceImportTally().ToCounts(), clock.GetUtcNow());
			runs.Add(run);
			var recorded = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
			return recorded.IsFailure
				? recorded.ForwardFailure<ImportRun>()
				: Result.Failure<ImportRun>(RetailErrors.ImportNotGranted, ResultExceptionType.Conflict);
		}

		runs.Add(run);
		return await IsClaimedAsync(source.Name, run.Id, cancellationToken).ConfigureAwait(false)
			? await ReadAsync(source, run, cancellationToken).ConfigureAwait(false)
			: Result.Failure<ImportRun>(RetailErrors.ImportAlreadyRunning, ResultExceptionType.Conflict);
	}

	/// <summary>
	/// Runs the imports that were asked for; one whose source is busy keeps waiting.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the failure of a save.</returns>
	public async Task<Result> RunPendingAsync(CancellationToken cancellationToken)
	{
		await CloseAbandonedAsync(cancellationToken).ConfigureAwait(false);
		var pending = await runs.ListByStateAsync(ImportState.Pending, cancellationToken).ConfigureAwait(false);
		foreach (var id in pending.Select(run => run.Id).ToList())
		{
			var started = await RunPendingAsync(id, cancellationToken).ConfigureAwait(false);
			if (started.IsFailure)
			{
				return started;
			}
		}

		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts one waiting run, when its source is known, granted and free.
	/// </summary>
	/// <param name="id">The run.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the failure of a save.</returns>
	private async Task<Result> RunPendingAsync(ImportRunId id, CancellationToken cancellationToken)
	{
		// Read again: the import before this one cleared what was tracked.
		var run = await runs.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (run is not { State: ImportState.Pending })
		{
			return Result.Success();
		}

		var source = Find(run.Source, run.Partition);
		if (source is null || !await IsGrantedAsync(source, cancellationToken).ConfigureAwait(false))
		{
			run.Fail(RetailErrors.ImportNotGranted.Code, new PriceImportTally().ToCounts(), clock.GetUtcNow());
			return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		}

		run.Begin(clock.GetUtcNow());
		if (!await IsClaimedAsync(source.Name, run.Id, cancellationToken).ConfigureAwait(false))
		{
			return Result.Success();
		}

		var read = await ReadAsync(source, run, cancellationToken).ConfigureAwait(false);
		return read.IsSuccess ? Result.Success() : read.ForwardFailure();
	}

	/// <summary>
	/// Finds the source that reads a partition.
	/// </summary>
	/// <param name="sourceName">The source.</param>
	/// <param name="partition">The partition.</param>
	/// <returns>The source, or <see langword="null"/>.</returns>
	private IPriceSource? Find(string sourceName, string partition) =>
		sources.FirstOrDefault(candidate => string.Equals(candidate.Name, sourceName, StringComparison.Ordinal)
			&& candidate.Partitions.Contains(partition, StringComparer.Ordinal));

	/// <summary>
	/// Checks that the source is switched on and has an approved grant today.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it may be imported.</returns>
	private async Task<bool> IsGrantedAsync(IPriceSource source, CancellationToken cancellationToken)
	{
		var grant = await grants.FindAsync(source.Name, cancellationToken).ConfigureAwait(false);
		return source.IsEnabled && grant?.AllowsImportOn(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)) == true;
	}

	/// <summary>
	/// Fails the runs whose process is gone, so that they can be retried and no longer block their source.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are closed.</returns>
	private async Task CloseAbandonedAsync(CancellationToken cancellationToken)
	{
		var running = await runs.ListByStateAsync(ImportState.Running, cancellationToken).ConfigureAwait(false);
		var abandoned = running.Where(run => run.IsAbandonedAt(clock.GetUtcNow())).ToList();
		if (abandoned.Count == 0)
		{
			return;
		}

		abandoned.ForEach(run => run.Fail(RetailErrors.ImportInterrupted.Code, new ImportCounts(run.Read, run.Accepted, run.Known, run.Quarantined), clock.GetUtcNow()));
		var closed = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (closed.IsFailure)
		{
			// Another host closed them first.
			runs.DiscardStagedChanges();
		}
	}

	/// <summary>
	/// Saves a run as running, unless another one of its source already is.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="id">The run to start.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether this run may read the source.</returns>
	private async Task<bool> IsClaimedAsync(string source, ImportRunId id, CancellationToken cancellationToken)
	{
		var running = await runs.ListByStateAsync(ImportState.Running, cancellationToken).ConfigureAwait(false);
		var isFree = !running.Any(other => other.Id != id && string.Equals(other.Source, source, StringComparison.Ordinal));
		var claimed = isFree && (await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false)).IsSuccess;
		if (!claimed)
		{
			runs.DiscardStagedChanges();
		}

		return claimed;
	}

	/// <summary>
	/// Reads the source and closes the run, whatever happens on the way.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="run">The running run.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The closed run, or the failure of the closing save.</returns>
	private async Task<Result<ImportRun>> ReadAsync(IPriceSource source, ImportRun run, CancellationToken cancellationToken)
	{
		var id = run.Id;
		var tally = new PriceImportTally();
		string? failure;
		try
		{
			var written = await WriteAllAsync(source, run.Partition, tally, cancellationToken).ConfigureAwait(false);
			failure = written.IsSuccess ? null : written.Error.Code;
		}
		catch (Exception unreadable) when (unreadable is HttpRequestException or IOException or InvalidDataException)
		{
			// The source is outside our control; the run keeps the failure for the back office and the retry.
			failure = RetailErrors.SourceUnreachable.Code;
		}
		catch (Exception interruption)
		{
			// Cancellation and defects too must not leave the run claiming to be running.
			await CloseInterruptedAsync(id, tally, interruption).ConfigureAwait(false);
			throw;
		}

		return await CloseAsync(id, failure, tally, CancellationToken.None).ConfigureAwait(false);
	}

	/// <summary>
	/// Records an interrupted run as far as possible while its failure is on the way to the caller.
	/// </summary>
	/// <param name="id">The run.</param>
	/// <param name="tally">What was seen.</param>
	/// <param name="interruption">
	/// What stopped the run. When closing fails too, the type of that second failure is added to its data under
	/// <see cref="CloseFailureKey"/>.
	/// </param>
	/// <returns>A task that completes when the attempt ended.</returns>
	private async Task CloseInterruptedAsync(ImportRunId id, PriceImportTally tally, Exception interruption)
	{
		try
		{
			await CloseAsync(id, RetailErrors.ImportInterrupted.Code, tally, CancellationToken.None).ConfigureAwait(false);
		}
		catch (Exception closing) when (closing is not OutOfMemoryException)
		{
			// The first failure is the one to report; a run left running is failed once it counts as abandoned.
			interruption.Data[CloseFailureKey] = closing.GetType().Name;
		}
	}

	/// <summary>
	/// Ends a run on a clean unit of work.
	/// </summary>
	/// <param name="id">The run.</param>
	/// <param name="failure">The failure code, or <see langword="null"/> for success.</param>
	/// <param name="tally">What was seen.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The run, or the failure of the save.</returns>
	private async Task<Result<ImportRun>> CloseAsync(ImportRunId id, string? failure, PriceImportTally tally, CancellationToken cancellationToken)
	{
		runs.DiscardStagedChanges();
		var run = await runs.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (run is null)
		{
			return Result.Failure<ImportRun>(RetailErrors.RunNotFound, ResultExceptionType.NotFound);
		}

		if (failure is null)
		{
			run.Succeed(tally.ToCounts(), clock.GetUtcNow());
		}
		else
		{
			run.Fail(failure, tally.ToCounts(), clock.GetUtcNow());
		}

		var closed = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return closed.IsSuccess ? run : closed.ForwardFailure<ImportRun>();
	}

	/// <summary>
	/// Stores every price of the source in batches.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="partition">The part.</param>
	/// <param name="tally">The counts, updated.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the failure of a save.</returns>
	private async Task<Result> WriteAllAsync(IPriceSource source, string partition, PriceImportTally tally, CancellationToken cancellationToken)
	{
		var chains = await stores.ListChainsAsync(cancellationToken).ConfigureAwait(false);
		var lookups = new ImportContext(
			chains,
			await products.ListBarcodesAsync(cancellationToken).ConfigureAwait(false),
			new Dictionary<string, StoreId>(await stores.ListExternalAsync(cancellationToken).ConfigureAwait(false), StringComparer.Ordinal));
		var batch = new List<SourcePrice>(BatchSize);
		await foreach (var price in source.ReadAsync(partition, [.. chains.Select(chain => chain.Name)], cancellationToken).ConfigureAwait(false))
		{
			tally.Read++;
			batch.Add(price);
			if (batch.Count < BatchSize)
			{
				continue;
			}

			var written = await writer.WriteAsync(source.Name, batch, lookups, tally, cancellationToken).ConfigureAwait(false);
			if (written.IsFailure)
			{
				return written;
			}

			batch.Clear();
		}

		return await writer.WriteAsync(source.Name, batch, lookups, tally, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
