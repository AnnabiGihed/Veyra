namespace Veyra.Jobs.Features.Operations;

using Hangfire;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.Application.Features.Operations.Cleanup;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes records past their retention. Running it again removes nothing more.
/// </summary>
/// <param name="sender">Sends the command.</param>
/// <param name="logger">The log; it carries counts only.</param>
public sealed partial class RetentionCleanupJob(ISender sender, ILogger<RetentionCleanupJob> logger)
{
	#region Constants
	/// <summary>
	/// How often the scheduler retries a cleanup that failed.
	/// </summary>
	private const int Attempts = 3;

	/// <summary>
	/// How long a second worker waits for the running one before giving up, in seconds.
	/// </summary>
	private const int LockSeconds = 600;
	#endregion

	#region Public Methods
	/// <summary>
	/// Removes the receipts, challenges, sessions, proposals, push attempts and push devices past their retention, and logs the counts.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the removal is saved and logged.</returns>
	/// <exception cref="InvalidOperationException">The cleanup failed, so that the scheduler tries again.</exception>
	[AutomaticRetry(Attempts = Attempts)]
	[DisableConcurrentExecution(LockSeconds)]
	public async Task RunAsync(CancellationToken cancellationToken)
	{
		var result = await sender.Send(new RunRetentionCleanupCommand(), cancellationToken).ConfigureAwait(false);
		if (result.IsFailure)
		{
			throw new InvalidOperationException($"The retention cleanup failed: {result.Error.Code}");
		}

		var removed = result.Value;
		LogRemoved(logger, removed.Receipts, removed.Challenges, removed.Sessions, removed.Proposals, removed.PushAttempts, removed.PushDevices);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records how many records of each kind a cleanup removed.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="receipts">The removed operation receipts.</param>
	/// <param name="challenges">The removed sign-in challenges.</param>
	/// <param name="sessions">The removed sessions.</param>
	/// <param name="proposals">The removed schedule proposals.</param>
	/// <param name="attempts">The removed push attempts.</param>
	/// <param name="devices">The removed push devices.</param>
	[LoggerMessage(Level = LogLevel.Information, Message = "Retention removed {Receipts} receipts, {Challenges} challenges, {Sessions} sessions, {Proposals} proposals, {Attempts} push attempts and {Devices} push devices")]
	private static partial void LogRemoved(ILogger logger, int receipts, int challenges, int sessions, int proposals, int attempts, int devices);
	#endregion
}
