namespace Veyra.Jobs.Features.Retail;

using Hangfire;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Imports every switched-on source of a cadence. Importing again adds nothing, so a retry is safe.
/// </summary>
/// <param name="sources">The price sources.</param>
/// <param name="sender">Sends the command.</param>
/// <param name="logger">The log; it carries codes and counts only.</param>
public sealed partial class PriceImportJob(IEnumerable<IPriceSource> sources, ISender sender, ILogger<PriceImportJob> logger)
{
	#region Constants
	/// <summary>
	/// How often the scheduler retries a run that failed.
	/// </summary>
	private const int Attempts = 3;

	/// <summary>
	/// How long a second worker waits for the running one before giving up, in seconds.
	/// </summary>
	private const int LockSeconds = 600;
	#endregion

	#region Public Methods
	/// <summary>
	/// Imports every part of every switched-on source of a cadence.
	/// </summary>
	/// <param name="cadence">How often the wanted sources publish.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when every part was tried.</returns>
	/// <exception cref="InvalidOperationException">An import failed, so that the scheduler tries again.</exception>
	[AutomaticRetry(Attempts = Attempts)]
	[DisableConcurrentExecution(LockSeconds)]
	public async Task RunAsync(SourceCadence cadence, CancellationToken cancellationToken)
	{
		var failed = 0;
		foreach (var source in sources.Where(candidate => candidate.Cadence == cadence && candidate.IsEnabled))
		{
			foreach (var partition in source.Partitions)
			{
				var result = await sender.Send(new ImportPricesCommand(source.Name, partition), cancellationToken).ConfigureAwait(false);
				if (result.IsFailure)
				{
					// A retry cannot help a source without a grant or one that is already being imported. A run whose result
					// could not be saved is closed by a later import, once it counts as abandoned.
					LogNotRun(logger, source.Name, result.Error.Code);
					continue;
				}

				var run = result.Value;
				LogImported(logger, run.Source, run.State, run.Read, run.Accepted, run.Quarantined);
				failed += run.State == ImportState.Failed ? 1 : 0;
			}
		}

		if (failed > 0)
		{
			throw new InvalidOperationException($"{failed} price imports failed.");
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records that an import did not run, or that its result could not be saved.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="source">The name of the source.</param>
	/// <param name="code">The error code.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "Price import of {Source} did not run: {Code}")]
	private static partial void LogNotRun(ILogger logger, string source, string code);

	/// <summary>
	/// Records the outcome of one import.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="source">The name of the source.</param>
	/// <param name="state">How the import ended.</param>
	/// <param name="read">The number of prices read.</param>
	/// <param name="accepted">The number of prices accepted.</param>
	/// <param name="quarantined">The number of prices held back for a staff check.</param>
	[LoggerMessage(Level = LogLevel.Information, Message = "Price import of {Source}: {State}, read {Read}, accepted {Accepted}, quarantined {Quarantined}")]
	private static partial void LogImported(ILogger logger, string source, ImportState state, int read, int accepted, int quarantined);
	#endregion
}
